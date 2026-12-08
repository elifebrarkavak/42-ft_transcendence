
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
    }
}