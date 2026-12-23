using TeamFlow.Api.Data.Seed;
using TeamFlow.Api.Extensions;
using TeamFlow.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Servis kayıtları: her konu Extensions/ altında kendi dosyasında.
builder.Services
    .AddApiControllers()                    // controller'lar, FluentValidation, hata formatı, OpenAPI
    .AddAppOptions()                        // Jwt, Smtp, Seed, RateLimit config'i (startup'ta doğrulanır)
    .AddDatabase(builder.Configuration)     // EF Core + Npgsql
    .AddAppIdentity()                       // Identity: kullanıcı, parola kuralları, lockout
    .AddLoginRateLimiter()                  // login'e IP başına limit
    .AddJwtCookieAuthentication()           // cookie'deki JWT ile kimlik doğrulama
    .AddAppAuthorization();                 // policy'ler: OrgMember/OrgManager/OrgAdmin, SiteAdmin

var app = builder.Build();

app.ApplyMigrations();

// İlk SITE_ADMIN: SEED_ADMIN_EMAIL / SEED_ADMIN_PASSWORD verilmişse (Data/Seed/AdminSeeder.cs).
await app.SeedAdminAsync();

// HTTP pipeline: sıra önemli, istek yukarıdan aşağı geçer.

// 1) En başta: exception'ları ve body'siz hata cevaplarını { status, code } formatına çevirir.
app.UseApiErrorResponses();

// 2) nginx'in X-Forwarded-For / X-Forwarded-Proto header'ları: gerçek istemci IP'si (rate limit) ve https.
app.UseReverseProxyHeaders();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Docker'da http→https yönlendirmesini nginx yapar; API orada düz http (api:8080).
    app.UseHttpsRedirection();
}

app.UseRateLimiter();

// Cookie'deki JWT'yi okuyup kullanıcıyı (HttpContext.User) belirler.
app.UseAuthentication();

// Online durumu: giriş yapmış kullanıcının LastSeenAt'ini günceller (en fazla dakikada bir).
// Kullanıcı ancak UseAuthentication'dan sonra belli olur. Authorization'dan önce:
// 403 alan istek de aktivite sayılır.
app.UseMiddleware<LastSeenMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
