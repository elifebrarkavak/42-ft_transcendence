using System.ComponentModel.DataAnnotations;

namespace TeamFlow.Api.Options;

// Env: Jwt__Secret, Jwt__ExpiresMinutes  (.env: JWT_SECRET, JWT_EXPIRES_MINUTES)
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    // HMAC-SHA256 imzası için en az 32 karakter (256 bit).
    [Required, MinLength(32)]
    public string Secret { get; init; } = string.Empty;

    [Range(1, 1440)]
    public int ExpiresMinutes { get; init; } = 60;
}
