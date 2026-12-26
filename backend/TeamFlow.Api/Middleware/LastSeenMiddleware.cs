using Microsoft.EntityFrameworkCore;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Extensions;

namespace TeamFlow.Api.Middleware;

// Giriş yapmış kullanıcının her isteğinde LastSeenAt'i günceller (online durumu için).
// DB'ye en fazla OnlineStatus.UpdateInterval'da (1 dk) bir yazar.
public class LastSeenMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LastSeenMiddleware> _logger;

    public LastSeenMiddleware(RequestDelegate next, ILogger<LastSeenMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    // AppDbContext scoped: constructor'a değil buraya (her istek için) gelir.
    public async Task InvokeAsync(HttpContext context, AppDbContext db)
    {
        if (context.User.Identity?.IsAuthenticated == true
            && context.User.GetUserId() is Guid userId)
        {
            var now = DateTime.UtcNow;
            var threshold = now - OnlineStatus.UpdateInterval;

            try
            {
                // Tek koşullu UPDATE: son 1 dk içinde yazıldıysa 0 satır etkilenir, yazma olmaz.
                // ExecuteUpdate change tracker'ı ve Identity'yi atlar: sadece LastSeenAt yazılır,
                // UpdatedAt ve ConcurrencyStamp değişmez.
                await db.Users
                    .Where(u => u.Id == userId && (u.LastSeenAt == null || u.LastSeenAt < threshold))
                    .ExecuteUpdateAsync(s => s.SetProperty(u => u.LastSeenAt, now), context.RequestAborted);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Online bilgisi yan iş: yazılamazsa asıl istek yine de çalışsın.
                _logger.LogWarning(ex, "LastSeen update failed for user {UserId}", userId);
            }
        }

        await _next(context);
    }
}
