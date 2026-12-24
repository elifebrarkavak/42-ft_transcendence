using TeamFlow.Api.Domain;

namespace TeamFlow.Api.Dtos;

// GET /api/admin/users?page=&pageSize=&search=  (search: ad veya email içinde geçen)
public class AdminUserQuery : PageQuery
{
    public string? Search { get; set; }
}

// PUT /api/admin/users/{id}
public class AdminUpdateUserRequest
{
    public string? Name { get; set; }
    public string? Email { get; set; }
}

// PUT /api/admin/users/{id}/role   { "role": "SITE_ADMIN" }
public class UpdateSiteRoleRequest
{
    public string? Role { get; set; }
}

// Admin panelinin gördüğü kullanıcı. Parola / hash asla yok.
public record AdminUserResponse(
    Guid Id,
    string Name,
    string? Email,
    string? AvatarUrl,
    string SiteRole,
    DateTime CreatedAt,
    DateTime? LastSeenAt,
    bool IsLockedOut)
{
    public static AdminUserResponse From(ApplicationUser user, DateTimeOffset now) =>
        new(user.Id, user.Name, user.Email, user.AvatarUrl, user.SiteRole.ToString(),
            user.CreatedAt, user.LastSeenAt, user.LockoutEnd > now);
}
