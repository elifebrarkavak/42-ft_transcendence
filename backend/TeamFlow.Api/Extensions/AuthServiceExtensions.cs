using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TeamFlow.Api.Authorization;
using TeamFlow.Api.Options;
using TeamFlow.Api.Services;

namespace TeamFlow.Api.Extensions;

public static class AuthServiceExtensions
{
    // JWT auth: token Authorization header'dan değil, httpOnly cookie'den okunur.
    public static IServiceCollection AddJwtCookieAuthentication(this IServiceCollection services)
    {
        services.AddScoped<JwtTokenService>();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();

        // Secret'ı DI'daki JwtOptions'tan al (env / user-secrets; ValidateOnStart ile doğrulanmış).
        services
            .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((options, jwt) =>
            {
                // Claim adlarını olduğu gibi bırak ("sub", "role"); .NET'in uzun URI adlarına çevirme.
                options.MapInboundClaims = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwt.Value.Secret)),
                    ValidateLifetime = true,
                    ValidateIssuer = false,   // tek uygulama: token'ı üreten de doğrulayan da biz
                    ValidateAudience = false,
                    NameClaimType = "name",
                    RoleClaimType = "role"    // [Authorize(Roles = "SITE_ADMIN")] bu claim'e bakar
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Cookies[JwtTokenService.CookieName];
                        return Task.CompletedTask;
                    },

                    // İmza geçerli token'ın kullanıcısı DB'de hâlâ var mı, rolü ne? Silinen kullanıcı anonim olur,
                    // rol değişikliği bir sonraki istekte geçerli (Authorization/CurrentUserTokenValidator.cs).
                    OnTokenValidated = CurrentUserTokenValidator.ValidateAsync
                };
            });

        return services;
    }
}
