using Microsoft.EntityFrameworkCore;
using TeamFlow.Api.Data;
using Microsoft.AspNetCore.Identity;
using TeamFlow.Api.Domain;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using TeamFlow.Api.Middleware;
using TeamFlow.Api.Options;
using TeamFlow.Api.Services;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using FluentValidation;
using TeamFlow.Api.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// ValidationFilter: her action'dan önce body'yi FluentValidation ile doğrular (Validators/).
builder.Services.AddControllers(options => options.Filters.Add<ValidationFilter>())
    .ConfigureApiBehaviorOptions(options =>
    {
        // NotFound(), 415 vb. body'siz cevaplar için ASP.NET kendi ProblemDetails'ini
        // üretmesin; onları UseStatusCodePages bizim formatımızla dolduracak.
        options.SuppressMapClientErrors = true;

        // Bozuk JSON, boş body, yanlış tip ("version": "abc", ?page=abc):
        // ASP.NET'in İngilizce hata metinleri yerine sadece INVALID_REQUEST.
        // Alan kuralları (REQUIRED vb.) sonra ValidationFilter'da VALIDATION_ERROR olur.
        options.InvalidModelStateResponseFactory = _ =>
            new BadRequestObjectResult(new ApiErrorResponse(
                StatusCodes.Status400BadRequest, "INVALID_REQUEST"));
    });

// Validators/ içindeki tüm AbstractValidator<T> sınıflarını IValidator<T> olarak kaydeder.
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

// Yakalanmamış exception'lar → GlobalExceptionHandler (Middleware/).
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Config kaynakları (sonraki öncekini ezer): appsettings.json → appsettings.{Env}.json
// → user-secrets (sadece Development) → environment variable'lar.
// Env isimleri '__' ile bölüm ayırır: Jwt__Secret = Jwt:Secret. Liste: docs/env-variables.md
builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<SmtpOptions>()
    .BindConfiguration(SmtpOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<SeedOptions>()
    .BindConfiguration(SeedOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string missing: set ConnectionStrings__DefaultConnection (env) or user-secrets.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services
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

builder.Services.AddOptions<RateLimitOptions>()
    .BindConfiguration(RateLimitOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Limiter kaydı uygulama kurulmadan yapıldığı için değerler config'den burada okunur.
var loginRateLimit = builder.Configuration
    .GetSection(RateLimitOptions.SectionName)
    .Get<RateLimitOptions>() ?? new RateLimitOptions();

// Login: IP başına dakikada 5 istek (RateLimit__* ile değiştirilebilir).
// Not: nginx arkasına geçince RemoteIpAddress nginx olur; o zaman ForwardedHeaders gerekir.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = async (context, cancellationToken) =>
    {
        // Frontend ne kadar beklemesi gerektiğini Retry-After'dan (saniye) okur.
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter =
                ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
        }

        await ApiErrors.WriteAsync(
            context.HttpContext,
            StatusCodes.Status429TooManyRequests,
            "RATE_LIMITED",
            cancellationToken: cancellationToken);
    };
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = loginRateLimit.LoginPermitLimit,
                Window = TimeSpan.FromSeconds(loginRateLimit.LoginWindowSeconds)
            }));
});

// JWT auth: token Authorization header'dan değil, httpOnly cookie'den okunur.
builder.Services.AddScoped<JwtTokenService>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

// Secret'ı DI'daki JwtOptions'tan al (env / user-secrets; ValidateOnStart ile doğrulanmış).
builder.Services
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
            }
        };
    });

var app = builder.Build();

// Bekleyen migration'ları uygula (docker compose up'ta boş DB'de tabloları oluşturur).
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.

// 1) En başta: sonraki middleware/controller'larda atılan her exception'ı yakalar.
app.UseExceptionHandler();

// 2) Body'si olmayan 4xx/5xx cevapları (bilinmeyen route 404, 405, 415, 401, 403...)
//    { status, code } ile doldurur. Body yazılmış cevaplara (TASK_NOT_FOUND gibi) dokunmaz.
app.UseStatusCodePages(context =>
    ApiErrors.WriteAsync(
        context.HttpContext,
        context.HttpContext.Response.StatusCode,
        cancellationToken: context.HttpContext.RequestAborted));

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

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
