namespace TeamFlow.Api.Domain;

// Global (site) rolü. Organizasyon rolünden (ADMIN/MANAGER/MEMBER) ayrıdır.
// Üye adları API'deki string'le aynı: "USER", "SITE_ADMIN".
public enum SiteRole
{
    USER,
    SITE_ADMIN
}
