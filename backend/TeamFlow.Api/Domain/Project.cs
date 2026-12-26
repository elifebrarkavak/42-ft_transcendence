namespace TeamFlow.Api.Domain;

// Organizasyona ait proje. Task'lar projeye bağlıdır; yetki projenin org'undaki rolden gelir.
public class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public Guid OrganizationId { get; set; }               // FK → Organizations (cascade)
    public Organization Organization { get; set; } = null!;

    public Guid? CreatedByUserId { get; set; }             // FK → AspNetUsers (SetNull)
    public ApplicationUser? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Postgres xmin: satır her güncellendiğinde değişir. Eski version ile PUT → 409 CONCURRENCY_CONFLICT.
    public uint Version { get; set; }

    public List<TaskItem> Tasks { get; set; } = new();
}
