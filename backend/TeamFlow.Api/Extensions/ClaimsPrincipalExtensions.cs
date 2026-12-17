using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace TeamFlow.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    // JWT'deki "sub" claim'i = kullanıcı id'si (JwtTokenService koyar). Yoksa ya da Guid değilse null.
    public static Guid? GetUserId(this ClaimsPrincipal user) =>
        Guid.TryParse(user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var id) ? id : null;
}
