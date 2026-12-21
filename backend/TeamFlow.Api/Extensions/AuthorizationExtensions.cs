using Microsoft.AspNetCore.Authorization;
using TeamFlow.Api.Authorization;
using TeamFlow.Api.Domain;

namespace TeamFlow.Api.Extensions;

public static class AuthorizationExtensions
{
    // Policy'ler (Authorization/Policies.cs) ve onları değerlendiren handler'lar.
    // Handler'lar AppDbContext kullandığı için scoped.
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

            options.AddPolicy(Policies.SiteAdmin, policy =>
                policy.RequireAuthenticatedUser().AddRequirements(new SiteAdminRequirement()));
        });

        services.AddScoped<IAuthorizationHandler, OrganizationRoleHandler>();
        services.AddScoped<IAuthorizationHandler, SiteAdminHandler>();

        return services;
    }
}
