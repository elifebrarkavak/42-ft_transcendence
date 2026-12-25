using Microsoft.AspNetCore.Authorization;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Extensions;
using TeamFlow.Api.Services;

namespace TeamFlow.Api.Authorization;

// Resource-based authorization: resource = organizationId (Guid).
// Rol JWT'den değil OrganizationMembers tablosundan okunur: rol org'a göre değişir ve değişince hemen geçerli olur.
// Üye değilse başarısızlık nedeni NotMember: controller 404 döner (org'un varlığı sızmaz), rol yetmezse 403.
public sealed class OrganizationRoleHandler : AuthorizationHandler<OrganizationRoleRequirement, Guid>
{
    public const string NotMember = "NOT_MEMBER";

    private readonly AppDbContext _db;

    public OrganizationRoleHandler(AppDbContext db)
    {
        _db = db;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, OrganizationRoleRequirement requirement, Guid organizationId)
    {
        var userId = context.User.GetUserId();
        var role = userId is null ? null : await _db.GetOrganizationRoleAsync(organizationId, userId.Value);

        if (role is null)
        {
            context.Fail(new AuthorizationFailureReason(this, NotMember));
            return;
        }

        if (Rank(role.Value) >= Rank(requirement.Minimum))
            context.Succeed(requirement);
    }

    // Büyük sayı = daha çok yetki. Enum'un kendi sırasına (ADMIN = 0) güvenmek yerine açıkça yazıldı.
    private static int Rank(OrganizationRole role) => role switch
    {
        OrganizationRole.ADMIN => 3,
        OrganizationRole.MANAGER => 2,
        OrganizationRole.MEMBER => 1,
        _ => 0
    };
}
