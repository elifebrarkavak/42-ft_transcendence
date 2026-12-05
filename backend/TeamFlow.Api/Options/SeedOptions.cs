using System.ComponentModel.DataAnnotations;

namespace TeamFlow.Api.Options;

// Env: Seed__AdminEmail, Seed__AdminPassword  (.env: SEED_ADMIN_EMAIL, SEED_ADMIN_PASSWORD)
// Opsiyonel: boşsa seed admin oluşturulmaz.
public sealed class SeedOptions
{
    public const string SectionName = "Seed";

    [EmailAddress]
    public string? AdminEmail { get; init; }

    public string? AdminPassword { get; init; }
}
