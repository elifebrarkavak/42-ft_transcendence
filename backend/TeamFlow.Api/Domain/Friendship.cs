namespace TeamFlow.Api.Domain;

// İki kullanıcı arasındaki arkadaşlık (veya bekleyen istek).
// Requester isteği gönderen, Addressee isteği alan. Kabul edilince Status = ACCEPTED.
public class Friendship
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid RequesterId { get; set; }                  // FK → AspNetUsers (cascade)
    public ApplicationUser Requester { get; set; } = null!;

    public Guid AddresseeId { get; set; }                  // FK → AspNetUsers (cascade)
    public ApplicationUser Addressee { get; set; } = null!;

    public FriendshipStatus Status { get; set; } = FriendshipStatus.PENDING;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
