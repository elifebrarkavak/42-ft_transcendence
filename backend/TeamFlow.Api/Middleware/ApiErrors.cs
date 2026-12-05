using System.Text.Json.Serialization;

namespace TeamFlow.Api.Middleware;

// Tüm hata cevaplarının ortak şekli: { "status": 400, "code": "X", "errors": { ... } }
// errors sadece VALIDATION_ERROR'da dolu; null ise JSON'a hiç yazılmaz.
public record ApiErrorResponse(
    int Status,
    string Code,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    IDictionary<string, string[]>? Errors = null);

public static class ApiErrors
{
    // HTTP durum kodundan varsayılan hata kodu.
    // Controller kendi kodunu yazdıysa (örn. TASK_NOT_FOUND) bu kullanılmaz.
    public static string CodeFor(int status) => status switch
    {
        StatusCodes.Status400BadRequest => "INVALID_REQUEST",
        StatusCodes.Status401Unauthorized => "UNAUTHENTICATED",
        StatusCodes.Status403Forbidden => "FORBIDDEN",
        StatusCodes.Status404NotFound => "NOT_FOUND",
        StatusCodes.Status405MethodNotAllowed => "METHOD_NOT_ALLOWED",
        StatusCodes.Status409Conflict => "CONFLICT",
        StatusCodes.Status413PayloadTooLarge => "PAYLOAD_TOO_LARGE",
        StatusCodes.Status415UnsupportedMediaType => "UNSUPPORTED_MEDIA_TYPE",
        StatusCodes.Status429TooManyRequests => "RATE_LIMITED",
        StatusCodes.Status503ServiceUnavailable => "SERVICE_UNAVAILABLE",
        >= 500 => "INTERNAL_ERROR",
        _ => "HTTP_ERROR"
    };

    // Hata cevabını yazar. code verilmezse status'tan türetilir.
    public static Task WriteAsync(
        HttpContext context,
        int status,
        string? code = null,
        IDictionary<string, string[]>? errors = null,
        CancellationToken cancellationToken = default)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(
            new ApiErrorResponse(status, code ?? CodeFor(status), errors),
            cancellationToken);
    }
}
