using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Options;

namespace TeamFlow.Api.Services;

// Login sonrası JWT üretir ve auth cookie ayarlarını verir.
public class JwtTokenService
{
    // Tarayıcıdaki cookie adı. Program.cs'teki JwtBearer token'ı buradan okur.
    public const string CookieName = "teamflow_token";

    private readonly JwtOptions _options;

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public string CreateToken(ApplicationUser user)
    {
        // Claim'ler token'ın payload'ı: herkes okuyabilir, gizli bilgi konmaz.
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new Claim(JwtRegisteredClaimNames.Name, user.Name),
            new Claim("role", user.SiteRole.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_options.ExpiresMinutes),
            // Secret ile HMAC-SHA256 imzası: secret'ı bilmeyen geçerli token üretemez.
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    public CookieOptions CreateCookieOptions() => new()
    {
        HttpOnly = true,                 // JavaScript okuyamaz (XSS ile çalınamaz)
        Secure = true,                   // sadece HTTPS'te gönderilir
        SameSite = SameSiteMode.Strict,  // başka siteden gelen istekte gönderilmez (CSRF)
        Path = "/",
        Expires = DateTimeOffset.UtcNow.AddMinutes(_options.ExpiresMinutes)
    };
}
