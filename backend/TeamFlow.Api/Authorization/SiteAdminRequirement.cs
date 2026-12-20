using Microsoft.AspNetCore.Authorization;

namespace TeamFlow.Api.Authorization;

// "Kullanıcı şu an SITE_ADMIN mi?" SiteAdminHandler DB'ye bakarak değerlendirir.
public sealed class SiteAdminRequirement : IAuthorizationRequirement
{
}
