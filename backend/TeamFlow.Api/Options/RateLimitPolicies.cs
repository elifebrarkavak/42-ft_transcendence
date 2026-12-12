namespace TeamFlow.Api.Options;

// Rate limit policy adları: kayıtta (AddRateLimiter) ve controller'da ([EnableRateLimiting]) aynı sabit.
// Yazım hatası derleme hatası olur; çalışma anında "policy bulunamadı" sürprizi olmaz.
public static class RateLimitPolicies
{
    public const string Login = "login";
}
