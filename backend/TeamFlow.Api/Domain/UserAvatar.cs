namespace TeamFlow.Api.Domain;

// Kullanıcının avatar resmi. AspNetUsers'tan ayrı tabloda: login/me her seferinde
// user satırını okur, 2 MB'lık resmi her istekte taşımayalım.
public class UserAvatar
{
    public Guid UserId { get; set; }                     // PK + FK → AspNetUsers (cascade)
    public string ContentType { get; set; } = string.Empty; // image/png | image/jpeg | image/webp
    public byte[] Data { get; set; } = Array.Empty<byte>();
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
