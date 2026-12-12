using System.ComponentModel.DataAnnotations;

namespace TeamFlow.Api.Options;

// Env: RateLimit__LoginPermitLimit, RateLimit__LoginWindowSeconds
// Opsiyonel: verilmezse IP başına dakikada 5 login denemesi.
public sealed class RateLimitOptions
{
    public const string SectionName = "RateLimit";

    [Range(1, 10_000)]
    public int LoginPermitLimit { get; init; } = 5;

    [Range(1, 3600)]
    public int LoginWindowSeconds { get; init; } = 60;
}
