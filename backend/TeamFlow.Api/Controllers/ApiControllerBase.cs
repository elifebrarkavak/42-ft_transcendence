using Microsoft.AspNetCore.Mvc;
using TeamFlow.Api.Extensions;
using TeamFlow.Api.Middleware;

namespace TeamFlow.Api.Controllers;

// Controller'ların ortak parçaları: giriş yapan kullanıcının id'si ve { status, code } hata cevapları.
// Hata gövdesi her yerde aynı ApiErrorResponse (Middleware/ApiErrors.cs): frontend tek şekil görür.
public abstract class ApiControllerBase : ControllerBase
{
    // JWT'deki kullanıcı id'si; giriş yapılmamışsa null.
    protected Guid? CurrentUserId => User.GetUserId();

    // { "status": 404, "code": "USER_NOT_FOUND" }
    protected ObjectResult ApiError(int status, string code) =>
        StatusCode(status, new ApiErrorResponse(status, code));

    // { "status": 400, "code": "VALIDATION_ERROR", "errors": { "field": ["CODE"] } }
    protected ObjectResult ValidationError(string field, string code) =>
        ValidationErrors(new Dictionary<string, string[]> { [field] = new[] { code } });

    protected ObjectResult ValidationErrors(IDictionary<string, string[]> errors) =>
        StatusCode(StatusCodes.Status400BadRequest,
            new ApiErrorResponse(StatusCodes.Status400BadRequest, "VALIDATION_ERROR", errors));

    protected ObjectResult Unauthenticated() =>
        ApiError(StatusCodes.Status401Unauthorized, "UNAUTHENTICATED");

    protected ObjectResult Forbidden() =>
        ApiError(StatusCodes.Status403Forbidden, "FORBIDDEN");
}
