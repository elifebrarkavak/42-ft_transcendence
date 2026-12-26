namespace TeamFlow.Api.Domain;

// Kullanıcının bir organizasyondaki üyeliği ve rolü. (UserId, OrganizationId) unique: bir kişi bir org'da tek satır.
public class OrganizationMember
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid OrganizationId { get; set; }               // FK → Organizations (cascade)
    public Organization Organization { get; set; } = null!;

    public Guid UserId { get; set; }                       // FK → AspNetUsers (cascade)
    public ApplicationUser User { get; set; } = null!;

    public OrganizationRole Role { get; set; } = OrganizationRole.MEMBER;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
