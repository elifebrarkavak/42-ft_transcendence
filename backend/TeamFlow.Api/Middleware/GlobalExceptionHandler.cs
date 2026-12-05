using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace TeamFlow.Api.Middleware;

// Yakalanmamış her exception buraya düşer (Program.cs: app.UseExceptionHandler()).
// Amaç: istemciye her zaman { status, code } dönmek; stack trace sadece loga gider.
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // İstemci bağlantıyı kapattı: cevap yazacak kimse yok.
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            _logger.LogDebug("Request was cancelled by the client.");
            return true;
        }

        var (status, code) = exception switch
        {
            // Kestrel'in istek hataları (body çok büyük, bozuk istek vb.)
            BadHttpRequestException bad when bad.StatusCode == StatusCodes.Status413PayloadTooLarge
                => (StatusCodes.Status413PayloadTooLarge, "PAYLOAD_TOO_LARGE"),
            BadHttpRequestException
                => (StatusCodes.Status400BadRequest, "INVALID_REQUEST"),

            // Controller yakalamayı unuttuysa yine de 409 dönsün.
            DbUpdateConcurrencyException
                => (StatusCodes.Status409Conflict, "CONCURRENCY_CONFLICT"),

            _ => (StatusCodes.Status500InternalServerError, "INTERNAL_ERROR")
        };

        if (status >= 500)
            _logger.LogError(exception, "Unhandled exception on {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        else
            _logger.LogWarning(exception, "Request failed with {Code}", code);

        // Cevap yazılmaya başlandıysa başlıkları değiştiremeyiz; sadece logla.
        if (httpContext.Response.HasStarted)
            return true;

        await ApiErrors.WriteAsync(httpContext, status, code, cancellationToken: cancellationToken);
        return true;
    }
}
