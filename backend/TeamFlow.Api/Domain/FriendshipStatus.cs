namespace TeamFlow.Api.Domain;

// Arkadaşlık durumu. Üye adları API'deki string'le aynı: "PENDING", "ACCEPTED".
// Reddetme / arkadaşlıktan çıkarma = satırı silmek; ayrı REJECTED durumu yok.
public enum FriendshipStatus
{
    PENDING,
    ACCEPTED
}
