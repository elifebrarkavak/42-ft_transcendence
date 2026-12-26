using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Options;

namespace TeamFlow.Api.Data.Seed;

// İlk SITE_ADMIN'i oluşturur. Her başlangıçta çalışır, tekrar çalışması zararsızdır (idempotent):
// - email boş → hiçbir şey yapma
// - kullanıcı zaten var → SITE_ADMIN değilse yükselt (parolasına dokunma)
// - yok → parolayla oluştur. Identity parolayı reddederse uyarı logla, uygulama yine açılır.
// Parola hiçbir log satırına yazılmaz.
public sealed class AdminSeeder
{
    public const string AdminName = "Admin";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SeedOptions _options;
    private readonly ILogger<AdminSeeder> _logger;

    public AdminSeeder(
        UserManager<ApplicationUser> userManager,
        IOptions<SeedOptions> options,
        ILogger<AdminSeeder> logger)
    {
        _userManager = userManager;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<AdminSeedResult> SeedAsync()
    {
        var email = _options.AdminEmail?.Trim();
        if (string.IsNullOrEmpty(email))
            return AdminSeedResult.Skipped;

        var existing = await _userManager.FindByEmailAsync(email);
        if (existing is not null)
        {
            if (existing.SiteRole == SiteRole.SITE_ADMIN)
                return AdminSeedResult.AlreadyAdmin;

            existing.SiteRole = SiteRole.SITE_ADMIN;
            existing.UpdatedAt = DateTime.UtcNow;
            var update = await _userManager.UpdateAsync(existing);
            if (!update.Succeeded)
                return Failed(update);

            _logger.LogInformation("Seed: existing user {Email} promoted to SITE_ADMIN", email);
            return AdminSeedResult.Promoted;
        }

        if (string.IsNullOrEmpty(_options.AdminPassword))
        {
            _logger.LogWarning("Seed: SEED_ADMIN_PASSWORD is empty, admin {Email} not created", email);
            return AdminSeedResult.Skipped;
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Name = AdminName,
            UserName = email,
            Email = email,
            SiteRole = SiteRole.SITE_ADMIN
        };

        var create = await _userManager.CreateAsync(user, _options.AdminPassword);
        if (!create.Succeeded)
            return Failed(create);

        _logger.LogInformation("Seed: SITE_ADMIN {Email} created", email);
        return AdminSeedResult.Created;
    }

    // Sadece Identity hata kodları loglanır (örn. PasswordRequiresDigit); parola değil.
    private AdminSeedResult Failed(IdentityResult result)
    {
        _logger.LogWarning("Seed: admin not saved: {Errors}",
            string.Join(", ", result.Errors.Select(e => e.Code)));
        return AdminSeedResult.Failed;
    }
}

public enum AdminSeedResult
{
    Skipped,
    AlreadyAdmin,
    Promoted,
    Created,
    Failed
}

public static class AdminSeederExtensions
{
    // Program.cs: migration'lardan sonra çağrılır (tablolar hazır olmalı).
    public static async Task<WebApplication> SeedAdminAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var seeder = ActivatorUtilities.CreateInstance<AdminSeeder>(scope.ServiceProvider);
        await seeder.SeedAsync();
        return app;
    }
}
