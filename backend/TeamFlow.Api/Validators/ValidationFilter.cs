using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;
using TeamFlow.Api.Middleware;

namespace TeamFlow.Api.Validators;

// Her controller action'ından önce çalışır (Program.cs'te global kayıtlı).
// Action'a gelen argümanın (örn. RegisterRequest) bir IValidator<T>'si varsa çalıştırır;
// hata varsa action hiç çalışmaz ve 400 VALIDATION_ERROR döner:
// { "status": 400, "code": "VALIDATION_ERROR", "errors": { "name": ["REQUIRED"] } }
// Bozuk JSON / yanlış tip bundan önce InvalidModelStateResponseFactory'de INVALID_REQUEST olur.
public class ValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var errors = new Dictionary<string, List<string>>();

        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null)
                continue;

            // IValidator<RegisterRequest> gibi tipi çalışma anında kur; validator yoksa (Guid id vb.) atla.
            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator)
                continue;

            var result = await validator.ValidateAsync(
                new ValidationContext<object>(argument), context.HttpContext.RequestAborted);

            foreach (var failure in result.Errors)
            {
                // "Name" → "name": JSON'daki alan adıyla aynı.
                var field = JsonNamingPolicy.CamelCase.ConvertName(failure.PropertyName);
                if (!errors.TryGetValue(field, out var codes))
                    errors[field] = codes = new List<string>();
                if (!codes.Contains(failure.ErrorCode))
                    codes.Add(failure.ErrorCode);
            }
        }

        if (errors.Count > 0)
        {
            context.Result = new BadRequestObjectResult(new ApiErrorResponse(
                StatusCodes.Status400BadRequest,
                "VALIDATION_ERROR",
                errors.ToDictionary(e => e.Key, e => e.Value.ToArray())));
            return;
        }

        await next();
    }
}
