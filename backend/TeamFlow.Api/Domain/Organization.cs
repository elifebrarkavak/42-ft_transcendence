namespace TeamFlow.Api.Domain;

// Kullanıcıların birlikte çalıştığı organizasyon. Yetki OrganizationMember.Role'den gelir;
// OwnerId sadece "kim oluşturdu" bilgisi (oluşturan kullanıcı silinirse null olur).
public class Organization
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public Guid? OwnerId { get; set; }                     // FK → AspNetUsers (SetNull)
    public ApplicationUser? Owner { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<OrganizationMember> Members { get; set; } = new();
    public List<Project> Projects { get; set; } = new();
}
