using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Extensions;

namespace TeamFlow.Api.Authorization;

// JWT'deki "role" claim'i token üretildiği anki rol: admin'liği alınan biri token süresi dolana kadar
// admin görünür. Admin endpoint'lerinde rol ayrıca DB'den okunur, rol değişikliği hemen geçerli olur.
public sealed class SiteAdminHandler : AuthorizationHandler<SiteAdminRequirement>
{
    private readonly AppDbContext _db;

    public SiteAdminHandler(AppDbContext db)
    {
        _db = db;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, SiteAdminRequirement requirement)
    {
        var userId = context.User.GetUserId();
        if (userId is null)
            return;

        var isSiteAdmin = await _db.Users
            .AsNoTracking()
            .AnyAsync(u => u.Id == userId && u.SiteRole == SiteRole.SITE_ADMIN);

        if (isSiteAdmin)
            context.Succeed(requirement);
    }
}
