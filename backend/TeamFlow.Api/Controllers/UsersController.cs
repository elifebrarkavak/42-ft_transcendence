using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Dtos;
using TeamFlow.Api.Services;

namespace TeamFlow.Api.Controllers;

[ApiController]
[Authorize] // login zorunlu; yoksa 401 UNAUTHENTICATED
[Route("api/users")]
public class UsersController : ApiControllerBase
{
    private const int SearchLimit = 20;
    private const int MaxAvatarBytes = 2 * 1024 * 1024; // 2 MB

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
            return ApiError(StatusCodes.Status404NotFound, "USER_NOT_FOUND");

        return Ok(PublicUserResponse.From(user));
    }

    // Kendi profilini güncelle. Şimdilik sadece ad (email değişmez; avatar aşağıda).
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateProfileRequest request)
    {
        // REQUIRED / MAX_LENGTH_100 kontrolü UpdateProfileRequestValidator'da.
        var name = request.Name?.Trim() ?? string.Empty;

        var user = await CurrentUserAsync();
        if (user is null)
            return Unauthenticated();

        user.Name = name;
        user.UpdatedAt = DateTime.UtcNow;

        // Identity hata fırlatmaz, sonuç döner. Aynı anda iki güncelleme olursa ConcurrencyStamp
        // tutmaz ve kayıt yapılmaz: 200 dönersek kullanıcı kaydedildi sanır.
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return ApiError(StatusCodes.Status409Conflict, "CONCURRENCY_CONFLICT");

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
        var myId = CurrentUserId;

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

    // Avatar yükle (multipart/form-data, alan adı "file"). png / jpg / webp, en fazla 2 MB.
    // 3 MB üstü istekleri Kestrel en baştan keser → 413 PAYLOAD_TOO_LARGE.
    [HttpPost("me/avatar")]
    [RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> UploadAvatar()
    {
        // Form elle okunur: limit aşılırsa ReadFormAsync 413 fırlatır → GlobalExceptionHandler
        // PAYLOAD_TOO_LARGE döner (parametre binding'i bunu INVALID_REQUEST'e çeviriyordu).
        if (!Request.HasFormContentType)
            return ValidationError("file", "REQUIRED");

        var form = await Request.ReadFormAsync();
        var file = form.Files.GetFile("file");

        if (file is null || file.Length == 0)
            return ValidationError("file", "REQUIRED");
        if (file.Length > MaxAvatarBytes)
            return ValidationError("file", "FILE_TOO_LARGE");

        using var stream = new MemoryStream();
        await file.CopyToAsync(stream);
        var data = stream.ToArray();

        // Tip dosyanın ilk byte'larından belirlenir (Services/ImageTypeDetector).
        var contentType = ImageTypeDetector.Detect(data);
        if (contentType is null)
            return ValidationError("file", "UNSUPPORTED_FILE_TYPE");

        var user = await CurrentUserAsync();
        if (user is null)
            return Unauthenticated();

        var now = DateTime.UtcNow;
        var avatar = await _db.UserAvatars.FindAsync(user.Id);
        if (avatar is null)
        {
            avatar = new UserAvatar { UserId = user.Id };
            _db.UserAvatars.Add(avatar);
        }
        avatar.ContentType = contentType;
        avatar.Data = data;
        avatar.UpdatedAt = now;

        // ?v= her yüklemede değişir: tarayıcı eski resmi cache'ten göstermesin.
        user.AvatarUrl = $"/api/users/{user.Id}/avatar?v={now.Ticks}";
        user.UpdatedAt = now;
        await _db.SaveChangesAsync();

        return Ok(MeResponse.From(user));
    }

    // Avatarı sil → frontend default avatarı gösterir. Avatar yoksa da 204.
    [HttpDelete("me/avatar")]
    public async Task<IActionResult> DeleteAvatar()
    {
        var user = await CurrentUserAsync();
        if (user is null)
            return Unauthenticated();

        var avatar = await _db.UserAvatars.FindAsync(user.Id);
        if (avatar is not null)
            _db.UserAvatars.Remove(avatar);

        if (avatar is not null || user.AvatarUrl is not null)
        {
            user.AvatarUrl = null;
            user.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        return NoContent();
    }

    // avatarUrl'in gösterdiği adres: resmin kendisi.
    [HttpGet("{id:guid}/avatar")]
    public async Task<IActionResult> GetAvatar(Guid id)
    {
        var avatar = await _db.UserAvatars.AsNoTracking().FirstOrDefaultAsync(a => a.UserId == id);
        if (avatar is null)
            return ApiError(StatusCodes.Status404NotFound, "AVATAR_NOT_FOUND");

        // Tarayıcı içeriğe bakıp tipi kendisi tahmin etmesin; sadece kayıtlı tip geçerli.
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(avatar.Data, avatar.ContentType);
    }

    private async Task<ApplicationUser?> CurrentUserAsync()
    {
        var id = CurrentUserId;
        return id is null ? null : await _userManager.FindByIdAsync(id.Value.ToString());
    }
}
