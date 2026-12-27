using System.Linq.Expressions;
using TeamFlow.Api.Domain;

namespace TeamFlow.Api.Dtos;

// POST /api/projects/{projectId}/tasks gövdesi. Status her zaman TODO başlar.
// priority verilmezse MEDIUM. deadline UTC ISO-8601 ve gelecekte olmalı.
public class CreateTaskRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Priority { get; set; }
    public DateTime? Deadline { get; set; }
    public Guid? AssignedUserId { get; set; }
}

// PUT /api/tasks/{id} gövdesi: tüm alanlar yerine yazılır (deadline / assignedUserId null = temizle).
public class UpdateTaskRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Status { get; set; }
    public string? Priority { get; set; }
    public DateTime? Deadline { get; set; }
    public Guid? AssignedUserId { get; set; }
    public uint? Version { get; set; }
}

// PATCH /api/tasks/{id}/status gövdesi: { "status": "IN_PROGRESS", "version": 123 }.
public class UpdateTaskStatusRequest
{
    public string? Status { get; set; }
    public uint? Version { get; set; }
}

// GET /api/tasks?projectId=&page=&pageSize= (Faz 5 arama / filtre parametreleri buraya eklenecek).
public class TaskListQuery : PageQuery
{
    public Guid? ProjectId { get; set; }
}

// assignedUser / createdBy null: atanmamış ya da kullanıcı silinmiş ("Deleted user").
public record TaskResponse(
    Guid Id,
    Guid ProjectId,
    string Title,
    string? Description,
    string Status,
    string Priority,
    DateTime? Deadline,
    UserSearchItem? AssignedUser,
    UserSearchItem? CreatedBy,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    uint Version)
{
    // Sorgu içinde (Select) kullanılır: kullanıcı adları aynı SQL'de join ile gelir.
    public static readonly Expression<Func<TaskItem, TaskResponse>> Projection = t => new TaskResponse(
        t.Id,
        t.ProjectId,
        t.Title,
        t.Description,
        t.Status.ToString(),
        t.Priority.ToString(),
        t.Deadline,
        t.AssignedUser == null
            ? null
            : new UserSearchItem(t.AssignedUser.Id, t.AssignedUser.Name, t.AssignedUser.AvatarUrl),
        t.CreatedBy == null
            ? null
            : new UserSearchItem(t.CreatedBy.Id, t.CreatedBy.Name, t.CreatedBy.AvatarUrl),
        t.CreatedAt,
        t.UpdatedAt,
        t.Version);
}
