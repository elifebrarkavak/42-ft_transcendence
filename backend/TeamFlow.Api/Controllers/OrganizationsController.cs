using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamFlow.Api.Authorization;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Dtos;

namespace TeamFlow.Api.Controllers;

// Organizasyon CRUD. Kural (plan 6.2): düzenle / sil sadece ADMIN; görüntüle her üye.
// Yetki org policy'leriyle (Authorization/): üye olmayana 404 (org'un var olduğu bile sızmaz),
// üye ama rolü yetmeyene 403.
// Alan kuralları (name REQUIRED / MAX_LENGTH_100, page / pageSize) validator'larda.
[ApiController]
[Authorize] // login zorunlu; yoksa 401 UNAUTHENTICATED
[Route("api/organizations")]
public class OrganizationsController : ApiControllerBase
{
    private readonly AppDbContext _db;
    private readonly IAuthorizationService _authorization;

    public OrganizationsController(AppDbContext db, IAuthorizationService authorization)
    {
        _db = db;
        _authorization = authorization;
    }

    // Sadece üye olduğum org'lar, isme göre. Başkalarının org'ları hiçbir listede görünmez.
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] PageQuery query)
    {
        var me = CurrentUserId;
        if (me is null)
            return Unauthenticated();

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
        var me = CurrentUserId;
        if (me is null)
            return Unauthenticated();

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
        var me = CurrentUserId;
        if (me is null)
            return Unauthenticated();

        if (await AuthorizeOrganizationAsync(_authorization, id, Policies.OrgMember) is { } denied)
            return denied;

        // Cevaptaki myRole için üyelik satırı org'la birlikte tek sorguda.
        var row = await _db.OrganizationMembers
            .AsNoTracking()
            .Where(m => m.OrganizationId == id && m.UserId == me)
            .Select(m => new { m.Role, m.Organization })
            .FirstOrDefaultAsync();

        // Policy kontrolü ile bu okuma arasında üyelik silinmiş olabilir (org silindi / üye çıkarıldı).
        if (row is null)
            return ApiError(StatusCodes.Status404NotFound, "ORGANIZATION_NOT_FOUND");

        return Ok(OrganizationResponse.From(row.Organization, row.Role));
    }

    // Sadece ADMIN: org adını değiştir.
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] OrganizationRequest request)
    {
        var me = CurrentUserId;
        if (me is null)
            return Unauthenticated();

        if (await AuthorizeOrganizationAsync(_authorization, id, Policies.OrgAdmin) is { } denied)
            return denied;

        var organization = await _db.Organizations.FirstAsync(o => o.Id == id);
        organization.Name = request.Name!.Trim();
        organization.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        // OrgAdmin policy'sinden geçti: rolü ADMIN.
        return Ok(OrganizationResponse.From(organization, OrganizationRole.ADMIN));
    }

    // Sadece ADMIN: org'u sil. Üyelikler, projeler ve projelerin task'ları Postgres FK cascade ile silinir.
    // "Emin misin?" onayı frontend'de.
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var me = CurrentUserId;
        if (me is null)
            return Unauthenticated();

        if (await AuthorizeOrganizationAsync(_authorization, id, Policies.OrgAdmin) is { } denied)
            return denied;

        // Members yüklenir: EF de silinecek üyelikleri bilir (Postgres zaten FK cascade ile siler).
        var organization = await _db.Organizations
            .Include(o => o.Members)
            .FirstAsync(o => o.Id == id);

        _db.Organizations.Remove(organization);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
