using TeamFlow.Api.Domain;

namespace TeamFlow.Api.Dtos;

// POST /api/friends/requests gövdesi: { "userId": "..." }.
// Guid? : alan gönderilmezse null gelir, controller REQUIRED döner.
public record SendFriendRequestRequest(Guid? UserId);

// Arkadaş listesindeki tek satır. Id = arkadaşın kullanıcı id'si
// (DELETE /api/friends/{userId} bu id ile çağrılır).
public record FriendResponse(Guid Id, string Name, string? AvatarUrl, bool IsOnline, DateTime? LastSeenAt)
{
    public static FriendResponse From(ApplicationUser user, DateTime now) =>
        new(user.Id, user.Name, user.AvatarUrl, OnlineStatus.IsOnline(user.LastSeenAt, now), user.LastSeenAt);
}

// Bekleyen istek. Id = friendship id (accept bununla çağrılır), User = karşı taraf.
public record FriendRequestResponse(Guid Id, UserSearchItem User, DateTime CreatedAt)
{
    public static FriendRequestResponse From(Friendship friendship, ApplicationUser other) =>
        new(friendship.Id, new UserSearchItem(other.Id, other.Name, other.AvatarUrl), friendship.CreatedAt);
}
