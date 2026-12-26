using TeamFlow.Api.Domain;

namespace TeamFlow.Api.Dtos;

// POST /api/organizations ve PUT /api/organizations/{id} gövdesi: { "name": "..." }.
public class OrganizationRequest
{
    public string? Name { get; set; }
}

// POST /api/organizations/{id}/members gövdesi: { "email": "...", "role": "MEMBER" }.
public class AddMemberRequest
{
    public string? Email { get; set; }
    public string? Role { get; set; }
}

// PUT /api/organizations/{id}/members/{userId} gövdesi: { "role": "MANAGER" }.
public class UpdateMemberRoleRequest
{
    public string? Role { get; set; }
}

// Org detayı. MyRole = isteği yapan kullanıcının bu org'daki rolü (frontend butonları buna göre gösterir).
public record OrganizationResponse(
    Guid Id, string Name, Guid? OwnerId, string MyRole, DateTime CreatedAt, DateTime UpdatedAt)
{
    public static OrganizationResponse From(Organization org, OrganizationRole myRole) =>
        new(org.Id, org.Name, org.OwnerId, myRole.ToString(), org.CreatedAt, org.UpdatedAt);
}

// "Org'larım" listesindeki tek satır.
public record OrganizationListItem(Guid Id, string Name, string MyRole, DateTime CreatedAt);

// Üye listesindeki tek satır. User.Id ile PUT/DELETE /members/{userId} çağrılır.
public record OrganizationMemberResponse(UserSearchItem User, string Role, DateTime JoinedAt)
{
    public static OrganizationMemberResponse From(OrganizationMember member, ApplicationUser user) =>
        new(new UserSearchItem(user.Id, user.Name, user.AvatarUrl), member.Role.ToString(), member.JoinedAt);
}
