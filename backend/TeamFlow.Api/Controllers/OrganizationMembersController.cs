using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Dtos;
using TeamFlow.Api.Services;

namespace TeamFlow.Api.Controllers;

// Org üyeleri. Kural (plan 6.2): ekle / rol değiştir / çıkar sadece ADMIN; listeyi her üye görür;
// herkes kendini çıkarabilir (org'dan ayrılma). Son ADMIN çıkarılamaz ve rolü düşürülemez:
// ADMIN'siz kalan org'u kimse yönetemez.
[ApiController]
[Authorize] // login zorunlu; yoksa 401 UNAUTHENTICATED
[Route("api/organizations/{organizationId:guid}/members")]
public class OrganizationMembersController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrganizationMembersController(AppDbContext db)
    {
        _db = db;
    }

    // Rol sırasına göre (ADMIN, MANAGER, MEMBER), sonra isme göre.
    [HttpGet]
    public async Task<IActionResult> List(Guid organizationId, [FromQuery] PageQuery query)
    {
        var me = CurrentUserId();
        if (me is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        if (await _db.GetOrganizationRoleAsync(organizationId, me.Value) is null)
            return OrganizationNotFound();

        var members = _db.OrganizationMembers
            .AsNoTracking()
            .Where(m => m.OrganizationId == organizationId);

        var totalCount = await members.CountAsync();

        // Role DB'de metin: "ADMIN" < "MANAGER" < "MEMBER" alfabetik sıra, rol sırasıyla aynı.
        var rows = await members
            .OrderBy(m => m.Role)
            .ThenBy(m => m.User.Name)
            .ThenBy(m => m.UserId)
            .Skip(query.Skip)
            .Take(query.PageSize)
            .Select(m => new { Member = m, m.User })
            .ToListAsync();

        var items = rows.Select(r => OrganizationMemberResponse.From(r.Member, r.User)).ToList();

        return Ok(new PagedResponse<OrganizationMemberResponse>(items, query.Page, query.PageSize, totalCount));
    }

    // Sadece ADMIN: kayıtlı bir kullanıcıyı email ile ekle.
    [HttpPost]
    public async Task<IActionResult> Add(Guid organizationId, [FromBody] AddMemberRequest request)
    {
        var me = CurrentUserId();
        if (me is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        var myRole = await _db.GetOrganizationRoleAsync(organizationId, me.Value);
        if (myRole is null)
            return OrganizationNotFound();
        if (myRole != OrganizationRole.ADMIN)
            return Forbidden();

        // Identity email'i büyük harfe çevrilmiş haliyle de saklar (NormalizedEmail, index'li).
        var normalizedEmail = request.Email!.Trim().ToUpperInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail);
        if (user is null)
            return NotFound(new { status = 404, code = "USER_NOT_FOUND" });

        var alreadyMember = await _db.OrganizationMembers
            .AnyAsync(m => m.OrganizationId == organizationId && m.UserId == user.Id);
        if (alreadyMember)
            return AlreadyMember();

        var member = new OrganizationMember
        {
            OrganizationId = organizationId,
            UserId = user.Id,
            Role = Enum.Parse<OrganizationRole>(request.Role!)
        };
        _db.OrganizationMembers.Add(member);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Aynı kişi aynı anda iki kez eklendi: unique (UserId, OrganizationId) ikincisini durdurdu.
            return AlreadyMember();
        }

        return StatusCode(StatusCodes.Status201Created, OrganizationMemberResponse.From(member, user));
    }

    // Sadece ADMIN: üyenin rolünü değiştir.
    [HttpPut("{userId:guid}")]
    public async Task<IActionResult> ChangeRole(
        Guid organizationId, Guid userId, [FromBody] UpdateMemberRoleRequest request)
    {
        var me = CurrentUserId();
        if (me is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        var myRole = await _db.GetOrganizationRoleAsync(organizationId, me.Value);
        if (myRole is null)
            return OrganizationNotFound();
        if (myRole != OrganizationRole.ADMIN)
            return Forbidden();

        var member = await _db.OrganizationMembers
            .Include(m => m.User)
            .FirstOrDefaultAsync(m => m.OrganizationId == organizationId && m.UserId == userId);
        if (member is null)
            return MemberNotFound();

        var newRole = Enum.Parse<OrganizationRole>(request.Role!);
        if (member.Role == OrganizationRole.ADMIN
            && newRole != OrganizationRole.ADMIN
            && await IsOnlyAdminAsync(organizationId))
            return LastAdmin();

        member.Role = newRole;
        await _db.SaveChangesAsync();

        return Ok(OrganizationMemberResponse.From(member, member.User));
    }

    // ADMIN herkesi, diğer üyeler sadece kendini çıkarabilir (org'dan ayrılma).
    [HttpDelete("{userId:guid}")]
    public async Task<IActionResult> Remove(Guid organizationId, Guid userId)
    {
        var me = CurrentUserId();
        if (me is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        var myRole = await _db.GetOrganizationRoleAsync(organizationId, me.Value);
        if (myRole is null)
            return OrganizationNotFound();
        if (userId != me && myRole != OrganizationRole.ADMIN)
            return Forbidden();

        var member = await _db.OrganizationMembers
            .FirstOrDefaultAsync(m => m.OrganizationId == organizationId && m.UserId == userId);
        if (member is null)
            return MemberNotFound();

        if (member.Role == OrganizationRole.ADMIN && await IsOnlyAdminAsync(organizationId))
            return LastAdmin();

        _db.OrganizationMembers.Remove(member);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // Org'da tek ADMIN mi kaldı? Hedef ADMIN iken çağrılır: sonuç 1 ise o kişi son ADMIN.
    // Not: iki ADMIN aynı anda birbirini düşürürse ikisi de bu kontrolü geçebilir (bilinen sınır).
    private async Task<bool> IsOnlyAdminAsync(Guid organizationId) =>
        await _db.OrganizationMembers.CountAsync(m =>
            m.OrganizationId == organizationId && m.Role == OrganizationRole.ADMIN) <= 1;

    private NotFoundObjectResult OrganizationNotFound() =>
        NotFound(new { status = 404, code = "ORGANIZATION_NOT_FOUND" });

    private NotFoundObjectResult MemberNotFound() =>
        NotFound(new { status = 404, code = "MEMBER_NOT_FOUND" });

    private ConflictObjectResult AlreadyMember() =>
        Conflict(new { status = 409, code = "ALREADY_MEMBER" });

    private ConflictObjectResult LastAdmin() =>
        Conflict(new { status = 409, code = "LAST_ADMIN" });

    private ObjectResult Forbidden() =>
        StatusCode(StatusCodes.Status403Forbidden, new { status = 403, code = "FORBIDDEN" });

    private Guid? CurrentUserId() =>
        Guid.TryParse(User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var id) ? id : null;
}
