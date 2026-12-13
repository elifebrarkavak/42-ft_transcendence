
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TeamFlow.Api.Domain;
namespace TeamFlow.Api.Data;


// public class AppDbContext : DbContext
// {
//     public AppDbContext(DbContextOptions<AppDbContext> options) 
//         :base(options)
//     {
        
//     }
//     public DbSet<TaskItem> Tasks => Set<TaskItem>();
// }

public class AppDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<UserAvatar> UserAvatars => Set<UserAvatar>();
    public DbSet<Friendship> Friendships => Set<Friendship>();
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<OrganizationMember> OrganizationMembers => Set<OrganizationMember>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<TaskItem>(task =>
        {
            task.Property(item => item.Version)
                .IsRowVersion();

            task.HasIndex(item => item.CreatedAt);
        });

        builder.Entity<ApplicationUser>(user =>
        {
            // Enum DB'de int değil "USER" / "SITE_ADMIN" metni olarak saklanır.
            user.Property(item => item.SiteRole)
                .HasConversion<string>()
                .HasMaxLength(20);
        });

        builder.Entity<UserAvatar>(avatar =>
        {
            avatar.HasKey(item => item.UserId);
            avatar.Property(item => item.ContentType).HasMaxLength(20);

            // Kullanıcı silinince avatarı da silinir (GDPR).
            avatar.HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<UserAvatar>(item => item.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Friendship>(friendship =>
        {
            friendship.Property(item => item.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            // Aynı yönde ikinci istek DB seviyesinde engellenir.
            // Ters yön (B→A varken A→B) servis tarafında kontrol edilir.
            friendship.HasIndex(item => new { item.RequesterId, item.AddresseeId })
                .IsUnique();

            // "Bana gelen istekler" sorgusu için. Unique index sadece RequesterId ile başlayan aramaları hızlandırır.
            friendship.HasIndex(item => item.AddresseeId);

            // Kullanıcı kendine istek gönderemez.
            friendship.ToTable(table => table.HasCheckConstraint(
                "CK_Friendships_NotSelf", "\"RequesterId\" <> \"AddresseeId\""));

            // Kullanıcı silinince, iki taraftan hangisi olursa olsun arkadaşlık satırı da silinir.
            friendship.HasOne(item => item.Requester)
                .WithMany()
                .HasForeignKey(item => item.RequesterId)
                .OnDelete(DeleteBehavior.Cascade);

            friendship.HasOne(item => item.Addressee)
                .WithMany()
                .HasForeignKey(item => item.AddresseeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Organization>(organization =>
        {
            organization.Property(item => item.Name).HasMaxLength(100);

            // Oluşturan kullanıcı silinirse org kalır, sadece OwnerId boşalır (yetki rolden gelir).
            organization.HasOne(item => item.Owner)
                .WithMany()
                .HasForeignKey(item => item.OwnerId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<OrganizationMember>(member =>
        {
            member.Property(item => item.Role)
                .HasConversion<string>()
                .HasMaxLength(20);

            // Bir kişi bir org'da tek satır. İlk kolon UserId olduğu için bu index
            // "kullanıcının org'ları" sorgusunu da hızlandırır: ayrı UserId index'i gerekmez.
            member.HasIndex(item => new { item.UserId, item.OrganizationId })
                .IsUnique();

            // "Org'un üyeleri" sorgusu ve org silinirken cascade için.
            member.HasIndex(item => item.OrganizationId);

            // Org silinince üyelikleri de silinir.
            member.HasOne(item => item.Organization)
                .WithMany(item => item.Members)
                .HasForeignKey(item => item.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);

            // Kullanıcı silinince üyelikleri de silinir (GDPR).
            member.HasOne(item => item.User)
                .WithMany()
                .HasForeignKey(item => item.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}