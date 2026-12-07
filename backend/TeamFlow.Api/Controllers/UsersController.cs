using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Dtos;

namespace TeamFlow.Api.Controllers;

[ApiController]
[Authorize] // login zorunlu; yoksa 401 UNAUTHENTICATED
[Route("api/users")]
public class UsersController : ControllerBase
{
    private const int SearchLimit = 20;

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _db;

    public UsersController(UserManager<ApplicationUser> userManager, AppDbContext db)
    {
        _userManager = userManager;
        _db = db;
    }

    // Başka bir kullanıcının profili. Email dönmez.
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

        if (user is null)
            return NotFound(new { status = 404, code = "USER_NOT_FOUND" });

        return Ok(PublicUserResponse.From(user));
    }

    // Kendi profilini güncelle. Şimdilik sadece ad (email ve avatar ayrı iş).
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateProfileRequest request)
    {
        var name = request.Name?.Trim() ?? string.Empty;

        if (name.Length == 0)
            return ValidationError("name", "REQUIRED");
        if (name.Length > 100)
            return ValidationError("name", "MAX_LENGTH_100");

        var user = await CurrentUserAsync();
        if (user is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        user.Name = name;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        return Ok(MeResponse.From(user));
    }

    // Üye ekleme / task atama için kullanıcı arama: ad veya email içinde geçen.
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? q)
    {
        var text = q?.Trim() ?? string.Empty;
        if (text.Length < 2)
            return ValidationError("q", "MIN_LENGTH_2");

        // %, _ ve \ LIKE'ta özel karakter; düz metin olarak aransın.
        var escaped = text.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
        var pattern = $"%{escaped}%";
        var myId = CurrentUserId();

        var items = await _db.Users
            .AsNoTracking()
            .Where(u => u.Id != myId)
            .Where(u => EF.Functions.ILike(u.Name, pattern)
                     || EF.Functions.ILike(u.Email!, pattern))
            .OrderBy(u => u.Name)
            .Take(SearchLimit)
            .Select(u => new UserSearchItem(u.Id, u.Name, u.AvatarUrl))
            .ToListAsync();

        return Ok(new { items });
    }

    private Guid? CurrentUserId() =>
        Guid.TryParse(User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var id) ? id : null;

    private async Task<ApplicationUser?> CurrentUserAsync()
    {
        var id = CurrentUserId();
        return id is null ? null : await _userManager.FindByIdAsync(id.Value.ToString());
    }

    private BadRequestObjectResult ValidationError(string field, string code) =>
        BadRequest(new
        {
            status = 400,
            code = "VALIDATION_ERROR",
            errors = new Dictionary<string, string[]> { [field] = new[] { code } }
        });
}
