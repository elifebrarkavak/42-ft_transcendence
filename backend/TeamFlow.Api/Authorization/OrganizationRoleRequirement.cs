using Microsoft.AspNetCore.Authorization;
using TeamFlow.Api.Domain;

namespace TeamFlow.Api.Authorization;

// "Bu org'da en az şu rol gerekli." OrganizationRoleHandler değerlendirir.
public sealed class OrganizationRoleRequirement : IAuthorizationRequirement
{
    public OrganizationRoleRequirement(OrganizationRole minimum)
    {
        Minimum = minimum;
    }

    public OrganizationRole Minimum { get; }
}
