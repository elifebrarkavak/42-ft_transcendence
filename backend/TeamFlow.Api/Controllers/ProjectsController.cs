using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamFlow.Api.Authorization;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Dtos;

namespace TeamFlow.Api.Controllers;

// Proje CRUD. Kural (plan 6.2): görüntüle her üye; oluştur / düzenle MANAGER+; sil sadece ADMIN.
// Yetki projenin org'undaki rolden (org policy'leri). Üye olmayana 404 PROJECT_NOT_FOUND:
// başka org'un projesi ile hiç var olmayan proje aynı cevabı alır (varlığı sızmaz).
// Concurrency: PUT son okunan version'ı ister; arada biri değiştirdiyse DbUpdateConcurrencyException
// → GlobalExceptionHandler → 409 CONCURRENCY_CONFLICT.
[ApiController]
[Authorize] // login zorunlu; yoksa 401 UNAUTHENTICATED
[Route("api")]
public class ProjectsController : ApiControllerBase
{
    private const string ProjectNotFound = "PROJECT_NOT_FOUND";

    private readonly AppDbContext _db;
    private readonly IAuthorizationService _authorization;

    public ProjectsController(AppDbContext db, IAuthorizationService authorization)
    {
        _db = db;
        _authorization = authorization;
    }

    // Org'un projeleri, isme göre.
    [HttpGet("organizations/{organizationId:guid}/projects")]
    public async Task<IActionResult> List(Guid organizationId, [FromQuery] PageQuery query)
    {
        if (CurrentUserId is null)
            return Unauthenticated();

        if (await AuthorizeOrganizationAsync(_authorization, organizationId, Policies.OrgMember) is { } denied)
            return denied;

        var projects = _db.Projects
            .AsNoTracking()
            .Where(p => p.OrganizationId == organizationId);

        var totalCount = await projects.CountAsync();

        var rows = await projects
            .OrderBy(p => p.Name)
            .ThenBy(p => p.Id) // aynı isimli projeler sayfalar arasında kaymasın
            .Skip(query.Skip)
            .Take(query.PageSize)
            .ToListAsync();

        var items = rows.Select(ProjectResponse.From).ToList();
        return Ok(new PagedResponse<ProjectResponse>(items, query.Page, query.PageSize, totalCount));
    }

    [HttpPost("organizations/{organizationId:guid}/projects")]
    public async Task<IActionResult> Create(Guid organizationId, [FromBody] ProjectRequest request)
    {
        var me = CurrentUserId;
        if (me is null)
            return Unauthenticated();

        if (await AuthorizeOrganizationAsync(_authorization, organizationId, Policies.OrgManager) is { } denied)
            return denied;

        var now = DateTime.UtcNow;
        var project = new Project
        {
            OrganizationId = organizationId,
            Name = request.Name!.Trim(),
            Description = Clean(request.Description),
            CreatedByUserId = me,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, ProjectResponse.From(project));
    }

    [HttpGet("projects/{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        if (CurrentUserId is null)
            return Unauthenticated();

        if (await AuthorizeProjectAsync(id, Policies.OrgMember) is { } denied)
            return denied;

        var project = await _db.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (project is null) // yetki kontrolü ile bu okuma arasında silinmiş olabilir
            return ApiError(StatusCodes.Status404NotFound, ProjectNotFound);

        return Ok(ProjectResponse.From(project));
    }

    [HttpPut("projects/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProjectRequest request)
    {
        if (CurrentUserId is null)
            return Unauthenticated();

        if (await AuthorizeProjectAsync(id, Policies.OrgManager) is { } denied)
            return denied;

        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == id);
        if (project is null)
            return ApiError(StatusCodes.Status404NotFound, ProjectNotFound);

        // EF UPDATE'e "WHERE xmin = <istemcinin version'ı>" ekler. Satır değişmişse 0 satır güncellenir → 409.
        _db.Entry(project).Property(p => p.Version).OriginalValue = request.Version!.Value;
        project.Name = request.Name!.Trim();
        project.Description = Clean(request.Description);
        project.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(ProjectResponse.From(project));
    }

    // Sadece ADMIN. Task'lar Postgres FK cascade ile silinir. "Emin misin?" onayı frontend'de.
    [HttpDelete("projects/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (CurrentUserId is null)
            return Unauthenticated();

        if (await AuthorizeProjectAsync(id, Policies.OrgAdmin) is { } denied)
            return denied;

        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == id);
        if (project is null)
            return ApiError(StatusCodes.Status404NotFound, ProjectNotFound);

        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // Projenin org'unu bulur ve policy'yi o org için çalıştırır. Proje yok / üye değil → 404 PROJECT_NOT_FOUND.
    private async Task<ObjectResult?> AuthorizeProjectAsync(Guid projectId, string policy)
    {
        var organizationId = await _db.Projects
            .Where(p => p.Id == projectId)
            .Select(p => (Guid?)p.OrganizationId)
            .FirstOrDefaultAsync();

        if (organizationId is null)
            return ApiError(StatusCodes.Status404NotFound, ProjectNotFound);

        return await AuthorizeOrganizationAsync(_authorization, organizationId.Value, policy, ProjectNotFound);
    }

    // Boş / sadece boşluk açıklama null olarak saklanır.
    private static string? Clean(string? text) =>
        string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
