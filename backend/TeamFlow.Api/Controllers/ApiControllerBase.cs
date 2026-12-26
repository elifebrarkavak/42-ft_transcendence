using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamFlow.Api.Authorization;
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

    // Org policy kontrolü (Authorization/OrganizationRoleHandler). Geçerse null; geçmezse dönülecek hata:
    // üye değil → 404 notFoundCode (org'un varlığı sızmaz), üye ama rol yetmiyor → 403 FORBIDDEN.
    // Proje / task endpoint'leri notFoundCode olarak PROJECT_NOT_FOUND / TASK_NOT_FOUND verir:
    // başka org'un kaynağı ile hiç var olmayan kaynak aynı cevabı alır.
    protected async Task<ObjectResult?> AuthorizeOrganizationAsync(
        IAuthorizationService authorization, Guid organizationId, string policy,
        string notFoundCode = "ORGANIZATION_NOT_FOUND")
    {
        var result = await authorization.AuthorizeAsync(User, organizationId, policy);
        if (result.Succeeded)
            return null;

        var notMember = result.Failure?.FailureReasons
            .Any(reason => reason.Message == OrganizationRoleHandler.NotMember) == true;

        return notMember
            ? ApiError(StatusCodes.Status404NotFound, notFoundCode)
            : Forbidden();
    }
}
