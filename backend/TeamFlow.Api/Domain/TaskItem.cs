namespace TeamFlow.Api.Domain;

// Projeye ait görev. Org'u Project üzerinden bulunur (Task → Project → Organization).
public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public TaskItemStatus Status { get; set; } = TaskItemStatus.TODO;
    public TaskPriority Priority { get; set; } = TaskPriority.MEDIUM;
    public DateTime? Deadline { get; set; }                // UTC

    public Guid ProjectId { get; set; }                    // FK → Projects (cascade)
    public Project Project { get; set; } = null!;

    public Guid? AssignedUserId { get; set; }              // FK → AspNetUsers (SetNull); aynı org'un üyesi olmalı
    public ApplicationUser? AssignedUser { get; set; }

    public Guid? CreatedByUserId { get; set; }             // FK → AspNetUsers (SetNull); null = silinmiş kullanıcı
    public ApplicationUser? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Postgres xmin: eski version ile güncelleme → 409 CONCURRENCY_CONFLICT.
    public uint Version { get; set; }
}
