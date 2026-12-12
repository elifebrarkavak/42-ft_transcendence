using TeamFlow.Api.Options;

namespace TeamFlow.Api.Extensions;

public static class OptionsServiceExtensions
{
    // Config kaynakları (sonraki öncekini ezer): appsettings.json → appsettings.{Env}.json
    // → user-secrets (sadece Development) → environment variable'lar.
    // Env isimleri '__' ile bölüm ayırır: Jwt__Secret = Jwt:Secret. Liste: docs/env-variables.md
    public static IServiceCollection AddAppOptions(this IServiceCollection services)
    {
        services.AddValidatedOptions<JwtOptions>(JwtOptions.SectionName);
        services.AddValidatedOptions<SmtpOptions>(SmtpOptions.SectionName);
        services.AddValidatedOptions<SeedOptions>(SeedOptions.SectionName);
        services.AddValidatedOptions<RateLimitOptions>(RateLimitOptions.SectionName);

        return services;
    }

    // Bölümü sınıfa bağlar, [Required] / [Range] kurallarını uygulama açılırken kontrol eder:
    // eksik ya da hatalı config ilk istekte değil, startup'ta hata verir.
    private static void AddValidatedOptions<T>(this IServiceCollection services, string sectionName)
        where T : class
    {
        services.AddOptions<T>()
            .BindConfiguration(sectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();
    }
}
