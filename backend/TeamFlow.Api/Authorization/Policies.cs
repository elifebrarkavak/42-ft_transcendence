namespace TeamFlow.Api.Authorization;

// Policy adları. Org policy'leri resource-based: controller org id'sini verir,
// IAuthorizationService.AuthorizeAsync(User, organizationId, Policies.OrgAdmin).
public static class Policies
{
    public const string OrgMember = "OrgMember";   // en az MEMBER (her üye)
    public const string OrgManager = "OrgManager"; // en az MANAGER
    public const string OrgAdmin = "OrgAdmin";     // sadece ADMIN

    public const string SiteAdmin = "SiteAdmin";   // DB'de SiteRole = SITE_ADMIN
}
