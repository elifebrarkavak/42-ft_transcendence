using System.Threading.RateLimiting;
using Microsoft.Extensions.Options;
using TeamFlow.Api.Middleware;
using TeamFlow.Api.Options;

namespace TeamFlow.Api.Extensions;

public static class RateLimitExtensions
{
    // Login: IP başına dakikada 5 istek (RateLimit__* ile değiştirilebilir).
    // IP, nginx arkasında X-Forwarded-For'dan gelir (ReverseProxyExtensions; UseRateLimiter'dan önce çalışmalı).
    public static IServiceCollection AddLoginRateLimiter(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.OnRejected = async (context, cancellationToken) =>
            {
                // Frontend ne kadar beklemesi gerektiğini Retry-After'dan (saniye) okur.
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
                }

                await ApiErrors.WriteAsync(
                    context.HttpContext,
                    StatusCodes.Status429TooManyRequests,
                    "RATE_LIMITED",
                    cancellationToken: cancellationToken);
            };
            options.AddPolicy(RateLimitPolicies.Login, httpContext =>
            {
                // Değerler DI'daki RateLimitOptions'tan (AddAppOptions'ta ValidateOnStart ile doğrulandı).
                var limits = httpContext.RequestServices
                    .GetRequiredService<IOptions<RateLimitOptions>>().Value;

                return RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = limits.LoginPermitLimit,
                        Window = TimeSpan.FromSeconds(limits.LoginWindowSeconds)
                    });
            });
        });

        return services;
    }
}
