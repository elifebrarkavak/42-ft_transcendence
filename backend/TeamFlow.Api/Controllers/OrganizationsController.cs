using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Dtos;
using TeamFlow.Api.Services;

namespace TeamFlow.Api.Controllers;

// Organizasyon CRUD. Kural (plan 6.2): düzenle / sil sadece ADMIN; görüntüle her üye.
// Üye olmayana 404 (org'un var olduğu bile sızmaz), üye ama rolü yetmeyene 403.
// Alan kuralları (name REQUIRED / MAX_LENGTH_100, page / pageSize) validator'larda.
[ApiController]
[Authorize] // login zorunlu; yoksa 401 UNAUTHENTICATED
[Route("api/organizations")]
public class OrganizationsController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrganizationsController(AppDbContext db)
    {
        _db = db;
    }

    // Sadece üye olduğum org'lar, isme göre. Başkalarının org'ları hiçbir listede görünmez.
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] PageQuery query)
    {
        var me = CurrentUserId();
        if (me is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        var memberships = _db.OrganizationMembers
            .AsNoTracking()
            .Where(m => m.UserId == me);

        var totalCount = await memberships.CountAsync();

        var rows = await memberships
            .OrderBy(m => m.Organization.Name)
            .ThenBy(m => m.OrganizationId) // aynı isimli org'lar sayfalar arasında kaymasın
            .Skip(query.Skip)
            .Take(query.PageSize)
            .Select(m => new { m.OrganizationId, m.Organization.Name, m.Role, m.Organization.CreatedAt })
            .ToListAsync();

        var items = rows
            .Select(r => new OrganizationListItem(r.OrganizationId, r.Name, r.Role.ToString(), r.CreatedAt))
            .ToList();

        return Ok(new PagedResponse<OrganizationListItem>(items, query.Page, query.PageSize, totalCount));
    }

    // Org oluştur; oluşturan otomatik ADMIN olur.
    // Org ve ADMIN üyeliği aynı SaveChangesAsync'te yazılır: EF tek çağrıyı tek DB transaction'ında yapar,
    // ikisinden biri başarısız olursa hiçbiri kaydedilmez (ADMIN'siz org oluşamaz).
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrganizationRequest request)
    {
        var me = CurrentUserId();
        if (me is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        var now = DateTime.UtcNow;
        var organization = new Organization
        {
            Name = request.Name!.Trim(),
            OwnerId = me,
            CreatedAt = now,
            UpdatedAt = now
        };
        organization.Members.Add(new OrganizationMember
        {
            UserId = me.Value,
            Role = OrganizationRole.ADMIN,
            JoinedAt = now
        });

        _db.Organizations.Add(organization);
        await _db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created,
            OrganizationResponse.From(organization, OrganizationRole.ADMIN));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var me = CurrentUserId();
        if (me is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        var myRole = await _db.GetOrganizationRoleAsync(id, me.Value);
        if (myRole is null)
            return OrganizationNotFound();

        var organization = await _db.Organizations.AsNoTracking().FirstAsync(o => o.Id == id);
        return Ok(OrganizationResponse.From(organization, myRole.Value));
    }

    // Sadece ADMIN: org adını değiştir.
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] OrganizationRequest request)
    {
        var me = CurrentUserId();
        if (me is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        var myRole = await _db.GetOrganizationRoleAsync(id, me.Value);
        if (myRole is null)
            return OrganizationNotFound();
        if (myRole != OrganizationRole.ADMIN)
            return Forbidden();

        var organization = await _db.Organizations.FirstAsync(o => o.Id == id);
        organization.Name = request.Name!.Trim();
        organization.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(OrganizationResponse.From(organization, myRole.Value));
    }

    // Sadece ADMIN: org'u sil. Üyelikler cascade ile silinir (Faz 4'te projeler ve task'lar da).
    // "Emin misin?" onayı frontend'de.
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var me = CurrentUserId();
        if (me is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        var myRole = await _db.GetOrganizationRoleAsync(id, me.Value);
        if (myRole is null)
            return OrganizationNotFound();
        if (myRole != OrganizationRole.ADMIN)
            return Forbidden();

        // Members yüklenir: EF de silinecek üyelikleri bilir (Postgres zaten FK cascade ile siler).
        var organization = await _db.Organizations
            .Include(o => o.Members)
            .FirstAsync(o => o.Id == id);

        _db.Organizations.Remove(organization);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    private NotFoundObjectResult OrganizationNotFound() =>
        NotFound(new { status = 404, code = "ORGANIZATION_NOT_FOUND" });

    private ObjectResult Forbidden() =>
        StatusCode(StatusCodes.Status403Forbidden, new { status = 403, code = "FORBIDDEN" });

    private Guid? CurrentUserId() =>
        Guid.TryParse(User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var id) ? id : null;
}
