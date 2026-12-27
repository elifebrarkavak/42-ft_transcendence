using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamFlow.Api.Authorization;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Dtos;
using TeamFlow.Api.Services;

namespace TeamFlow.Api.Controllers;

// Task CRUD. Kural (plan 6.2 / 8):
// - görüntüle her üye; oluştur / ata / tüm alanları düzenle MANAGER+; sil sadece ADMIN.
// - status'u MANAGER+ her task'ta, MEMBER sadece kendine atanmış task'ta değiştirir.
// - assignee aynı org'un üyesi olmalı; deadline oluştururken geçmiş olamaz (validator).
// Yetki task'ın projesinin org'undaki rolden. Üye olmayana 404 TASK_NOT_FOUND (varlığı sızmaz).
// Concurrency: PUT / PATCH son okunan version'ı ister → eskiyse 409 CONCURRENCY_CONFLICT (GlobalExceptionHandler).
[ApiController]
[Authorize] // login zorunlu; yoksa 401 UNAUTHENTICATED
[Route("api")]
public class TasksController : ApiControllerBase
{
    private const string TaskNotFound = "TASK_NOT_FOUND";
    private const string ProjectNotFound = "PROJECT_NOT_FOUND";

    private readonly AppDbContext _db;
    private readonly IAuthorizationService _authorization;

    public TasksController(AppDbContext db, IAuthorizationService authorization)
    {
        _db = db;
        _authorization = authorization;
    }

    [HttpPost("projects/{projectId:guid}/tasks")]
    public async Task<IActionResult> Create(Guid projectId, [FromBody] CreateTaskRequest request)
    {
        var me = CurrentUserId;
        if (me is null)
            return Unauthenticated();

        var organizationId = await _db.Projects
            .Where(p => p.Id == projectId)
            .Select(p => (Guid?)p.OrganizationId)
            .FirstOrDefaultAsync();
        if (organizationId is null)
            return ApiError(StatusCodes.Status404NotFound, ProjectNotFound);

        if (await AuthorizeOrganizationAsync(
                _authorization, organizationId.Value, Policies.OrgManager, ProjectNotFound) is { } denied)
            return denied;

        if (await AssigneeErrorAsync(organizationId.Value, request.AssignedUserId) is { } invalid)
            return invalid;

        var now = DateTime.UtcNow;
        var task = new TaskItem
        {
            ProjectId = projectId,
            Title = request.Title!.Trim(),
            Description = Clean(request.Description),
            Status = TaskItemStatus.TODO,
            Priority = request.Priority is null ? TaskPriority.MEDIUM : Enum.Parse<TaskPriority>(request.Priority),
            Deadline = UtcDate.ToUtc(request.Deadline),
            AssignedUserId = request.AssignedUserId,
            CreatedByUserId = me,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        return StatusCode(StatusCodes.Status201Created, await LoadResponseAsync(task.Id));
    }

    // Sadece üye olduğum org'ların task'ları, en yeni önce. projectId verilirse o projeyle sınırlı
    // (başka org'un projesi verilirse boş liste: varlığı sızmaz). Faz 5 arama / filtreleri buraya eklenecek.
    [HttpGet("tasks")]
    public async Task<IActionResult> List([FromQuery] TaskListQuery query)
    {
        var me = CurrentUserId;
        if (me is null)
            return Unauthenticated();

        var tasks = _db.Tasks
            .AsNoTracking()
            .Where(t => t.Project.Organization.Members.Any(m => m.UserId == me));

        if (query.ProjectId is { } projectId)
            tasks = tasks.Where(t => t.ProjectId == projectId);

        var totalCount = await tasks.CountAsync();

        var items = await tasks
            .OrderByDescending(t => t.CreatedAt)
            .ThenBy(t => t.Id) // aynı CreatedAt'te sıra sabit kalsın
            .Skip(query.Skip)
            .Take(query.PageSize)
            .Select(TaskResponse.Projection)
            .ToListAsync();

        return Ok(new PagedResponse<TaskResponse>(items, query.Page, query.PageSize, totalCount));
    }

    [HttpGet("tasks/{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        if (CurrentUserId is null)
            return Unauthenticated();

        if (await AuthorizeTaskAsync(id, Policies.OrgMember) is { } denied)
            return denied;

        var response = await LoadResponseAsync(id);
        return response is null ? NotFoundTask() : Ok(response);
    }

    // MANAGER+: tüm alanlar yerine yazılır.
    [HttpPut("tasks/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskRequest request)
    {
        if (CurrentUserId is null)
            return Unauthenticated();

        if (await AuthorizeTaskAsync(id, Policies.OrgManager) is { } denied)
            return denied;

        var task = await _db.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (task is null)
            return NotFoundTask();

        if (await AssigneeErrorAsync(task.Project.OrganizationId, request.AssignedUserId) is { } invalid)
            return invalid;

        // EF UPDATE'e "WHERE xmin = <istemcinin version'ı>" ekler. Satır değişmişse → 409.
        _db.Entry(task).Property(t => t.Version).OriginalValue = request.Version!.Value;
        task.Title = request.Title!.Trim();
        task.Description = Clean(request.Description);
        task.Status = Enum.Parse<TaskItemStatus>(request.Status!);
        task.Priority = Enum.Parse<TaskPriority>(request.Priority!);
        task.Deadline = UtcDate.ToUtc(request.Deadline);
        task.AssignedUserId = request.AssignedUserId;
        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(await LoadResponseAsync(id));
    }

    // Sadece status. MANAGER+ her task'ta; MEMBER sadece kendine atanmış task'ta (değilse 403).
    [HttpPatch("tasks/{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTaskStatusRequest request)
    {
        var me = CurrentUserId;
        if (me is null)
            return Unauthenticated();

        var task = await _db.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (task is null)
            return NotFoundTask();

        // Rol OrganizationMembers'tan (policy handler'ın kullandığı aynı kaynak). Üye değil → 404.
        var role = await _db.GetOrganizationRoleAsync(task.Project.OrganizationId, me.Value);
        if (role is null)
            return NotFoundTask();

        if (role == OrganizationRole.MEMBER && task.AssignedUserId != me)
            return Forbidden();

        _db.Entry(task).Property(t => t.Version).OriginalValue = request.Version!.Value;
        task.Status = Enum.Parse<TaskItemStatus>(request.Status!);
        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(await LoadResponseAsync(id));
    }

    // Sadece ADMIN.
    [HttpDelete("tasks/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (CurrentUserId is null)
            return Unauthenticated();

        if (await AuthorizeTaskAsync(id, Policies.OrgAdmin) is { } denied)
            return denied;

        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task is null)
            return NotFoundTask();

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // Task'ın org'unu (Task → Project → Organization) bulur ve policy'yi o org için çalıştırır.
    // Task yok / üye değil → 404 TASK_NOT_FOUND.
    private async Task<ObjectResult?> AuthorizeTaskAsync(Guid taskId, string policy)
    {
        var organizationId = await _db.Tasks
            .Where(t => t.Id == taskId)
            .Select(t => (Guid?)t.Project.OrganizationId)
            .FirstOrDefaultAsync();

        if (organizationId is null)
            return NotFoundTask();

        return await AuthorizeOrganizationAsync(_authorization, organizationId.Value, policy, TaskNotFound);
    }

    // Atanan kişi org'un üyesi değilse 400 VALIDATION_ERROR { assignedUserId: ["NOT_ORG_MEMBER"] }.
    // Kullanıcı hiç yoksa da aynı kod: üye olmayan kullanıcıların varlığı sızmaz.
    private async Task<ObjectResult?> AssigneeErrorAsync(Guid organizationId, Guid? assignedUserId)
    {
        if (assignedUserId is null)
            return null;

        var isMember = await _db.OrganizationMembers
            .AnyAsync(m => m.OrganizationId == organizationId && m.UserId == assignedUserId);

        return isMember ? null : ValidationError("assignedUserId", "NOT_ORG_MEMBER");
    }

    // Cevap her zaman DB'den okunur: assignedUser / createdBy adları ve yeni version gelsin.
    private Task<TaskResponse?> LoadResponseAsync(Guid id) =>
        _db.Tasks
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(TaskResponse.Projection)
            .FirstOrDefaultAsync();

    private ObjectResult NotFoundTask() => ApiError(StatusCodes.Status404NotFound, TaskNotFound);

    // Boş / sadece boşluk açıklama null olarak saklanır.
    private static string? Clean(string? text) =>
        string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
