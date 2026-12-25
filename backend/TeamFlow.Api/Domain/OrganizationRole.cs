namespace TeamFlow.Api.Domain;

// Organizasyon içi rol. Global rolden (SiteRole) ayrıdır: aynı kişi bir org'da ADMIN, diğerinde MEMBER olabilir.
// Üye adları API'deki string'le aynı: "ADMIN", "MANAGER", "MEMBER".
public enum OrganizationRole
{
    ADMIN,
    MANAGER,
    MEMBER
}
