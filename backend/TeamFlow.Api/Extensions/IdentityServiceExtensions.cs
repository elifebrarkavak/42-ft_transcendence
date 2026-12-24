using Microsoft.AspNetCore.Identity;
using TeamFlow.Api.Data;
using TeamFlow.Api.Domain;
using TeamFlow.Api.Services;
using TeamFlow.Api.Validators;

namespace TeamFlow.Api.Extensions;

public static class IdentityServiceExtensions
{
    // ASP.NET Core Identity: kullanıcı, parola hash'i (PBKDF2), lockout, roller.
    public static IServiceCollection AddAppIdentity(this IServiceCollection services)
    {
        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;

                options.Password.RequiredLength = PasswordRules.MinLength; // validator ile aynı sayı
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;

                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>();

        // Kullanıcı silme + org'ları sahipsiz bırakmama kuralı (admin silme, ileride GDPR).
        services.AddScoped<UserDeletionService>();

        return services;
    }
}
