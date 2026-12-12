using TeamFlow.Api.Domain;

namespace TeamFlow.Api.Dtos;

// Kullanıcının kendisine dönen tam bilgi (login, /auth/me, PUT /users/me).
// Parola/hash asla burada yok.
public record MeResponse(Guid Id, string Name, string? Email, string? AvatarUrl, string SiteRole)
{
    public static MeResponse From(ApplicationUser user) =>
        new(user.Id, user.Name, user.Email, user.AvatarUrl, user.SiteRole.ToString());
}

// Başkasına görünen bilgi (GET /users/{id}). Email yok: gizlilik.
public record PublicUserResponse(Guid Id, string Name, string? AvatarUrl, DateTime CreatedAt)
{
    public static PublicUserResponse From(ApplicationUser user) =>
        new(user.Id, user.Name, user.AvatarUrl, user.CreatedAt);
}

// Arama sonucundaki tek satır (üye ekleme / task atama listesi).
public record UserSearchItem(Guid Id, string Name, string? AvatarUrl);
