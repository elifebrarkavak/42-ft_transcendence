using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Dtos;

namespace TeamFlow.Api.Controllers;

[ApiController]
[Authorize] // login zorunlu; yoksa 401 UNAUTHENTICATED
[Route("api/friends")]
public class FriendsController : ControllerBase
{
    private readonly AppDbContext _db;

    public FriendsController(AppDbContext db)
    {
        _db = db;
    }

    // Arkadaş listesi (kabul edilmiş olanlar), online durumu dahil. Sayfasız: liste küçük.
    [HttpGet]
    public async Task<IActionResult> GetFriends()
    {
        var me = CurrentUserId();
        if (me is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        // Ben requester ya da addressee olabilirim; karşı taraf diğer uç.
        var friends = await _db.Friendships
            .AsNoTracking()
            .Where(f => f.Status == FriendshipStatus.ACCEPTED
                     && (f.RequesterId == me || f.AddresseeId == me))
            .Select(f => f.RequesterId == me ? f.Addressee : f.Requester)
            .OrderBy(u => u.Name)
            .ToListAsync();

        // isOnline SQL'e çevrilmez; satırlar geldikten sonra bellekte hesaplanır.
        var now = DateTime.UtcNow;
        var items = friends.Select(u => FriendResponse.From(u, now));

        return Ok(new { items });
    }

    // Bekleyen istekler: bana gelenler (kabul / reddet) ve benim gönderdiklerim (iptal).
    [HttpGet("requests")]
    public async Task<IActionResult> GetRequests()
    {
        var me = CurrentUserId();
        if (me is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        var pending = await _db.Friendships
            .AsNoTracking()
            .Include(f => f.Requester)
            .Include(f => f.Addressee)
            .Where(f => f.Status == FriendshipStatus.PENDING
                     && (f.RequesterId == me || f.AddresseeId == me))
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();

        var incoming = pending
            .Where(f => f.AddresseeId == me)
            .Select(f => FriendRequestResponse.From(f, f.Requester));
        var outgoing = pending
            .Where(f => f.RequesterId == me)
            .Select(f => FriendRequestResponse.From(f, f.Addressee));

        return Ok(new { incoming, outgoing });
    }

    // Arkadaşlık isteği gönder. Karşı taraf bana zaten istek attıysa istek otomatik kabul edilir.
    [HttpPost("requests")]
    public async Task<IActionResult> SendRequest([FromBody] SendFriendRequestRequest request)
    {
        var me = CurrentUserId();
        if (me is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        if (request.UserId is null || request.UserId == Guid.Empty)
            return ValidationError("userId", "REQUIRED");

        var otherId = request.UserId.Value;
        if (otherId == me)
            return ValidationError("userId", "CANNOT_FRIEND_SELF");

        var other = await _db.Users.FirstOrDefaultAsync(u => u.Id == otherId);
        if (other is null)
            return NotFound(new { status = 404, code = "USER_NOT_FOUND" });

        // İki yönde de bak: unique index sadece aynı yönü engeller.
        var existing = await FindBetweenAsync(me.Value, otherId);

        if (existing is not null)
        {
            if (existing.Status == FriendshipStatus.ACCEPTED)
                return Conflict(new { status = 409, code = "ALREADY_FRIENDS" });

            if (existing.RequesterId == me)
                return Conflict(new { status = 409, code = "FRIEND_REQUEST_EXISTS" });

            // Karşı taraf bana zaten istek atmış: ikimiz de istiyoruz, kabul et.
            // Ters yönde ikinci satır hiç oluşmaz.
            existing.Status = FriendshipStatus.ACCEPTED;
            await _db.SaveChangesAsync();
            return Ok(FriendResponse.From(other, DateTime.UtcNow));
        }

        var friendship = new Friendship { RequesterId = me.Value, AddresseeId = otherId };
        _db.Friendships.Add(friendship);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Aynı istek aynı anda iki kez geldi: unique index ikincisini durdurdu.
            return Conflict(new { status = 409, code = "FRIEND_REQUEST_EXISTS" });
        }

        return StatusCode(StatusCodes.Status201Created, FriendRequestResponse.From(friendship, other));
    }

    // Bana gelen isteği kabul et. id = friendship id (GET /requests'teki incoming[].id).
    [HttpPost("requests/{id:guid}/accept")]
    public async Task<IActionResult> AcceptRequest(Guid id)
    {
        var me = CurrentUserId();
        if (me is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        var friendship = await _db.Friendships
            .Include(f => f.Requester)
            .FirstOrDefaultAsync(f => f.Id == id);

        // Yok, bana gelmemiş ya da zaten kabul edilmiş: hepsi 404.
        // Başkasının isteğine 403 dönseydik o isteğin var olduğunu söylemiş olurduk.
        if (friendship is null
            || friendship.AddresseeId != me
            || friendship.Status != FriendshipStatus.PENDING)
            return NotFound(new { status = 404, code = "FRIEND_REQUEST_NOT_FOUND" });

        friendship.Status = FriendshipStatus.ACCEPTED;
        await _db.SaveChangesAsync();

        return Ok(FriendResponse.From(friendship.Requester, DateTime.UtcNow));
    }

    // userId ile aradaki satırı sil, durum fark etmez. Üç işi tek endpoint görür:
    // arkadaşlıktan çıkar (ACCEPTED), gelen isteği reddet, gönderdiğim isteği iptal et (PENDING).
    [HttpDelete("{userId:guid}")]
    public async Task<IActionResult> Remove(Guid userId)
    {
        var me = CurrentUserId();
        if (me is null)
            return Unauthorized(new { status = 401, code = "UNAUTHENTICATED" });

        var friendship = await FindBetweenAsync(me.Value, userId);
        if (friendship is null)
            return NotFound(new { status = 404, code = "FRIENDSHIP_NOT_FOUND" });

        _db.Friendships.Remove(friendship);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    // İki kullanıcı arasındaki satır (yön fark etmez). Unique + yön kontrolü sayesinde en fazla bir tane.
    private Task<Friendship?> FindBetweenAsync(Guid a, Guid b) =>
        _db.Friendships.FirstOrDefaultAsync(f =>
            (f.RequesterId == a && f.AddresseeId == b)
            || (f.RequesterId == b && f.AddresseeId == a));

    private BadRequestObjectResult ValidationError(string field, string code) =>
        BadRequest(new
        {
            status = 400,
            code = "VALIDATION_ERROR",
            errors = new Dictionary<string, string[]> { [field] = new[] { code } }
        });

    private Guid? CurrentUserId() =>
        Guid.TryParse(User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var id) ? id : null;
}
