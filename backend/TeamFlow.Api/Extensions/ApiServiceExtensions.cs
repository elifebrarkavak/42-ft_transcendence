using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TeamFlow.Api.Middleware;
using TeamFlow.Api.Validators;

namespace TeamFlow.Api.Extensions;

public static class ApiServiceExtensions
{
    // Controller'lar, validation, hata formatı ve OpenAPI.
    public static IServiceCollection AddApiControllers(this IServiceCollection services)
    {
        // ValidationFilter: her action'dan önce body'yi FluentValidation ile doğrular (Validators/).
        services.AddControllers(options => options.Filters.Add<ValidationFilter>())
            .ConfigureApiBehaviorOptions(options =>
            {
                // NotFound(), 415 vb. body'siz cevaplar için ASP.NET kendi ProblemDetails'ini
                // üretmesin; onları UseStatusCodePages bizim formatımızla dolduracak.
                options.SuppressMapClientErrors = true;

                // Bozuk JSON, boş body, yanlış tip ("version": "abc", ?page=abc):
                // ASP.NET'in İngilizce hata metinleri yerine sadece INVALID_REQUEST.
                // Alan kuralları (REQUIRED vb.) sonra ValidationFilter'da VALIDATION_ERROR olur.
                options.InvalidModelStateResponseFactory = _ =>
                    new BadRequestObjectResult(new ApiErrorResponse(
                        StatusCodes.Status400BadRequest, "INVALID_REQUEST"));
            });

        // Validators/ içindeki tüm AbstractValidator<T> sınıflarını IValidator<T> olarak kaydeder.
        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

        // Yakalanmamış exception'lar → GlobalExceptionHandler (Middleware/).
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        services.AddOpenApi();

        return services;
    }
}
