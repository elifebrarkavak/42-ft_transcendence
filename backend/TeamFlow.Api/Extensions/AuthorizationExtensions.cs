using Microsoft.AspNetCore.Authorization;
using TeamFlow.Api.Authorization;
using TeamFlow.Api.Domain;

namespace TeamFlow.Api.Extensions;

public static class AuthorizationExtensions
{
    // Org policy'leri (Authorization/Policies.cs) ve onları değerlendiren handler.
    // Handler AppDbContext kullandığı için scoped. Site rolü policy değil: [Authorize(Roles = ...)]
    // ile kontrol edilir, "role" claim'ini CurrentUserTokenValidator DB'den günceller.
    public static IServiceCollection AddAppAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(Policies.OrgMember, policy =>
                policy.AddRequirements(new OrganizationRoleRequirement(OrganizationRole.MEMBER)));
            options.AddPolicy(Policies.OrgManager, policy =>
                policy.AddRequirements(new OrganizationRoleRequirement(OrganizationRole.MANAGER)));
            options.AddPolicy(Policies.OrgAdmin, policy =>
                policy.AddRequirements(new OrganizationRoleRequirement(OrganizationRole.ADMIN)));
        });

        services.AddScoped<IAuthorizationHandler, OrganizationRoleHandler>();

        return services;
    }
}
