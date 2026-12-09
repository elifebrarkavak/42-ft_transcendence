namespace TeamFlow.Api.Domain;

// Online kuralı tek yerde: LastSeenAt son 2 dakika içindeyse kullanıcı online.
// LastSeen middleware ve arkadaş listesi aynı sabiti kullanır.
public static class OnlineStatus
{
    public static readonly TimeSpan Window = TimeSpan.FromMinutes(2);

    public static bool IsOnline(DateTime? lastSeenAt, DateTime now) =>
        lastSeenAt is not null && now - lastSeenAt.Value <= Window;
}
