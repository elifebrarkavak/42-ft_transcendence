using TeamFlow.Api.Middleware;

namespace TeamFlow.Api.Extensions;

public static class PipelineExtensions
{
    // Tüm hata cevapları { status, code } formatında. Pipeline'ın en başında çağrılmalı.
    public static WebApplication UseApiErrorResponses(this WebApplication app)
    {
        // 1) Sonraki middleware/controller'larda atılan her exception'ı yakalar (GlobalExceptionHandler).
        app.UseExceptionHandler();

        // 2) Body'si olmayan 4xx/5xx cevapları (bilinmeyen route 404, 405, 415, 401, 403...)
        //    { status, code } ile doldurur. Body yazılmış cevaplara (TASK_NOT_FOUND gibi) dokunmaz.
        app.UseStatusCodePages(context =>
            ApiErrors.WriteAsync(
                context.HttpContext,
                context.HttpContext.Response.StatusCode,
                cancellationToken: context.HttpContext.RequestAborted));

        return app;
    }
}
