using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Dtos;
using TeamFlow.Api.Services;

namespace TeamFlow.Api.Controllers;

// Site admin paneli: kullanıcıları listele / görüntüle / düzenle / sil, site rolü ver (plan 6.1).
// Roles = "role" claim'i. Bu claim her istekte DB'deki güncel rolle değiştirilir
// (Authorization/CurrentUserTokenValidator.cs): admin'liği alınan birinin eski token'ı işe yaramaz.
// Giriş yoksa 401, admin değilse 403 FORBIDDEN (gövdeyi UseApiErrorResponses yazar).
// Admin kendini silemez ve kendi rolünü değiştiremez: böylece son SITE_ADMIN de düşürülemez
// (onu ancak başka bir admin düşürebilir).
[ApiController]
[Authorize(Roles = nameof(SiteRole.SITE_ADMIN))]
[Route("api/admin/users")]
public class AdminUsersController : ApiControllerBase
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly UserDeletionService _userDeletion;

    public AdminUsersController(
        AppDbContext db,
        UserManager<ApplicationUser> userManager,
        UserDeletionService userDeletion)
    {
        _db = db;
        _userManager = userManager;
        _userDeletion = userDeletion;
    }

    // Tüm kullanıcılar, ada göre. search: ad veya email içinde geçen (büyük/küçük harf fark etmez).
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] AdminUserQuery query)
    {
        var users = _db.Users.AsNoTracking();

        var search = query.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            var pattern = LikePattern.Contains(search);
            users = users.Where(u => EF.Functions.ILike(u.Name, pattern, LikePattern.Escape)
                                  || EF.Functions.ILike(u.Email!, pattern, LikePattern.Escape));
        }

        var totalCount = await users.CountAsync();

        var items = await users
            .OrderBy(u => u.Name)
            .ThenBy(u => u.Id) // aynı isimliler sayfalar arasında kaymasın
            .Skip(query.Skip)
            .Take(query.PageSize)
            .Select(AdminUserResponse.Projection(DateTimeOffset.UtcNow))
            .ToListAsync();

        return Ok(new PagedResponse<AdminUserResponse>(items, query.Page, query.PageSize, totalCount));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var user = await _db.Users
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(AdminUserResponse.Projection(DateTimeOffset.UtcNow))
            .FirstOrDefaultAsync();
        if (user is null)
            return UserNotFound();

        return Ok(user);
    }

    // Ad ve email. Parola buradan değişmez.
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] AdminUpdateUserRequest request)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null)
            return UserNotFound();

        var email = request.Email!.Trim();
        user.Name = request.Name!.Trim();
        user.Email = email;
        user.UserName = email; // login email ile; UserName register'daki gibi email'le aynı tutulur
        user.UpdatedAt = DateTime.UtcNow;

        // UpdateAsync normalize eder (NormalizedEmail) ve email'in başkasında olmadığını kontrol eder.
        IdentityResult result;
        try
        {
            result = await _userManager.UpdateAsync(user);
        }
        catch (DbUpdateException)
        {
            // Aynı email'e eşzamanlı iki değişiklik: unique index ikincisini durdurdu.
            return ValidationError("email", "EMAIL_ALREADY_USED");
        }

        if (!result.Succeeded)
        {
            var codes = result.Errors.Select(e => e.Code).ToList();
            if (codes.Contains("DuplicateEmail") || codes.Contains("DuplicateUserName"))
                return ValidationError("email", "EMAIL_ALREADY_USED");
            if (codes.Contains("InvalidEmail") || codes.Contains("InvalidUserName"))
                return ValidationError("email", "INVALID_EMAIL");
            return ApiError(StatusCodes.Status409Conflict, "CONCURRENCY_CONFLICT");
        }

        return Ok(AdminUserResponse.From(user, DateTimeOffset.UtcNow));
    }

    // Site rolü: USER / SITE_ADMIN. Rol her istekte DB'den okunduğu için değişiklik kullanıcının
    // bir sonraki isteğinde geçerli (yeniden login gerekmez); düşürülen admin hemen erişimini kaybeder.
    [HttpPut("{id:guid}/role")]
    public async Task<IActionResult> ChangeRole(Guid id, [FromBody] UpdateSiteRoleRequest request)
    {
        if (id == CurrentUserId)
            return CannotModifySelf();

        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null)
            return UserNotFound();

        user.SiteRole = Enum.Parse<SiteRole>(request.Role!);
        user.UpdatedAt = DateTime.UtcNow;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return ApiError(StatusCodes.Status409Conflict, "CONCURRENCY_CONFLICT");

        return Ok(AdminUserResponse.From(user, DateTimeOffset.UtcNow));
    }

    // Kullanıcıyı sil. Org'lar sahipsiz kalmaz (UserDeletionService): tek üyeli org'lar silinir,
    // tek ADMIN'i giden org'da en eski MANAGER (yoksa MEMBER) ADMIN olur. "Emin misin?" onayı frontend'de.
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (id == CurrentUserId)
            return CannotModifySelf();

        if (!await _userDeletion.DeleteAsync(id, HttpContext.RequestAborted))
            return UserNotFound();

        return NoContent();
    }

    private ObjectResult UserNotFound() =>
        ApiError(StatusCodes.Status404NotFound, "USER_NOT_FOUND");

    private ObjectResult CannotModifySelf() =>
        ApiError(StatusCodes.Status409Conflict, "CANNOT_MODIFY_SELF");
}
