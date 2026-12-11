namespace TeamFlow.Api.Domain;

// Online kuralı tek yerde: LastSeenAt son 2 dakika içindeyse kullanıcı online.
// LastSeenMiddleware LastSeenAt'i en fazla UpdateInterval'da bir yazar;
// arkadaş listesi Window ile online durumunu hesaplar.
public static class OnlineStatus
{
    public static readonly TimeSpan Window = TimeSpan.FromMinutes(2);

    // Window'dan kısa olmalı: yoksa aktif kullanıcı iki yazma arasında offline görünür.
    public static readonly TimeSpan UpdateInterval = TimeSpan.FromMinutes(1);

    public static bool IsOnline(DateTime? lastSeenAt, DateTime now) =>
        lastSeenAt is not null && now - lastSeenAt.Value <= Window;
}
