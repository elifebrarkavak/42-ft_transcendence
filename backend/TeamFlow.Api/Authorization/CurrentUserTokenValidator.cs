using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Extensions;

namespace TeamFlow.Api.Authorization;

// JWT stateless: token üretildiği anki durumu taşır. Silinen kullanıcının token'ı süresi dolana kadar geçerli,
// rolü değişen kullanıcının "role" claim'i eski kalır. İmza doğrulandıktan sonra (OnTokenValidated)
// kullanıcı DB'den okunur: yoksa istek anonim olur, varsa "role" claim'i DB'deki rolle değiştirilir.
// Maliyet: her authenticated istekte primary key ile tek, küçük bir sorgu.
public static class CurrentUserTokenValidator
{
    public const string RoleClaimType = "role";

    // JwtBearerEvents.OnTokenValidated'a verilir.
    public static async Task ValidateAsync(TokenValidatedContext context)
    {
        if (context.Principal is null)
            return;

        var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();

        if (!await ValidateAsync(context.Principal, db, context.HttpContext.RequestAborted))
            context.Fail("USER_NOT_FOUND"); // istek anonim olur: [Authorize] endpoint'ler 401 UNAUTHENTICATED
    }

    // Kullanıcı DB'de yoksa false. Varsa principal'daki rolü DB'deki rolle günceller.
    // Token'da "sub" yoksa (ya da Guid değilse) dokunmaz: o token zaten hiçbir kullanıcıya bağlanmaz.
    public static async Task<bool> ValidateAsync(
        ClaimsPrincipal principal, AppDbContext db, CancellationToken cancellationToken = default)
    {
        var userId = principal.GetUserId();
        if (userId is null)
            return true;

        // Sadece rol sütunu; kullanıcı yoksa null.
        var siteRole = await db.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => (SiteRole?)u.SiteRole)
            .FirstOrDefaultAsync(cancellationToken);

        if (siteRole is null)
            return false;

        if (principal.Identity is ClaimsIdentity identity)
        {
            foreach (var claim in identity.FindAll(RoleClaimType).ToList())
                identity.TryRemoveClaim(claim);

            identity.AddClaim(new Claim(RoleClaimType, siteRole.Value.ToString()));
        }

        return true;
    }
}
