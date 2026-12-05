# 02 — Login, hata yönetimi, concurrency ve config

`01-backend-temelleri.md` bölüm 36'da (login'e başlangıç) bitiyor. Bu not, o
tarihten sonra koda eklenen ama notlarda olmayan kısımları özetler.
Kod durumu: 5 Aralık 2026, branch `feat/backend-setup`.

## 1. Not 01'de artık geçerli olmayanlar

| Not 01'de | Güncel kod |
|-----------|------------|
| `/api/health/ping` ve `/api/health/greet` var (bölüm 5, 6, 16) | Kaldırıldı. Sadece `GET /api/health` var; DB'yi de kontrol ediyor (bölüm 7). |
| `GET /api/tasks` dizi döndürüyor (bölüm 13) | Sayfalı cevap: `{ items, page, pageSize, totalCount }` (bölüm 9). |
| PATCH sadece `title` alıyor (bölüm 17) | `title` + `version` zorunlu, çakışmada 409 (bölüm 8). |
| Silme: önce bul, sonra `Remove` (bölüm 23) | Tek sorgu: `ExecuteDeleteAsync` (bölüm 9). |
| LoginRequest yok, login yok (bölüm 36) | İkisi de var; JWT/cookie hâlâ yok (bölüm 2). |
| "Ortak hata yönetimi eksik" (bölüm 31) | `Middleware/` altında var (bölüm 5). |

## 2. Login endpoint'i

`POST /api/auth/login` — `Dtos/LoginRequest.cs` (`Email`, `Password`, nullable).

Akış:

```text
Validasyon (REQUIRED) → FindByEmailAsync → kilitli mi? → CheckPasswordAsync
→ başarısızsa AccessFailedAsync, başarılıysa ResetAccessFailedCountAsync → 200
```

| Durum | Cevap |
|-------|-------|
| Boş e-posta / parola | 400 `VALIDATION_ERROR` |
| Kullanıcı yok | 401 `INVALID_CREDENTIALS` |
| Parola yanlış | 401 `INVALID_CREDENTIALS` |
| Hesap kilitli | 423 `ACCOUNT_LOCKED` |
| Başarılı | 200 `{ id, name, email }` |

**Neden aynı 401?** "Kullanıcı yok" ile "parola yanlış" ayrı kod dönerse
saldırgan hangi e-postaların kayıtlı olduğunu öğrenir (user enumeration).

**Dummy hash (timing attack):** Kullanıcı yoksa da sahte bir hash doğrulanıyor:

```csharp
private static readonly string DummyPasswordHash =
    new PasswordHasher<ApplicationUser>().HashPassword(new ApplicationUser(), "dummy-password");
...
_userManager.PasswordHasher.VerifyHashedPassword(new ApplicationUser(), DummyPasswordHash, password);
```

PBKDF2 doğrulaması bilerek yavaştır. Kullanıcı yokken hemen cevap dönseydi,
cevap süresinden e-postanın kayıtlı olup olmadığı anlaşılırdı. Sahte doğrulama
iki durumun süresini eşitler.

**Lockout (`Program.cs`):** 5 yanlış denemeden sonra hesap 5 dakika kilitlenir.

```csharp
options.Lockout.AllowedForNewUsers = true;
options.Lockout.MaxFailedAccessAttempts = 5;
options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
```

`AccessFailedAsync` sayacı artırır; sınır aşılınca kilit tarihini yazar.
`ResetAccessFailedCountAsync` başarılı girişte sayacı sıfırlar.

**Eksik:** Login başarılı olunca henüz JWT üretilmiyor ve cookie yazılmıyor
(`// ı will create JWT and cookie`). Yani şu an "oturum" yok; sadece parola doğrulanıyor.

## 3. Rate limiting

Brute force'a karşı: login'e IP başına dakikada 5 istek.

```csharp
options.AddPolicy("login", httpContext =>
    RateLimitPartition.GetFixedWindowLimiter(
        httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(1)
        }));
```

- `AddPolicy("login", ...)`: İsimli kural; controller'da `[EnableRateLimiting("login")]` ile bağlanır.
- `GetFixedWindowLimiter`: Sabit pencere; her dakika sayaç sıfırlanır.
- Partition anahtarı IP: her IP'nin kendi sayacı var.
- Aşılınca 429 `RATE_LIMITED` ve `Retry-After` header'ı (kaç saniye beklenmeli).
- Pipeline'da `app.UseRateLimiter()` olmadan hiçbir kural çalışmaz.

**Lockout ile farkı:** Rate limit IP'ye bakar (bir IP'den çok istek). Lockout
hesaba bakar (bir hesaba çok yanlış parola, IP fark etmez). İkisi birlikte koruyor.

**Dikkat:** nginx arkasına geçince `RemoteIpAddress` herkes için nginx'in IP'si
olur; tüm kullanıcılar tek sayacı paylaşır. O zaman `UseForwardedHeaders` ile
`X-Forwarded-For` okunmalı.

## 4. Register'da yarış durumu (race condition)

```csharp
catch (DbUpdateException)
{
    return Conflict(... errors = new { email = new[] { "EMAIL_ALREADY_USED" } });
}
```

Identity önce "bu e-posta var mı?" diye bakar, sonra kaydeder. Aynı e-postayla
iki istek aynı anda gelirse ikisi de kontrolü geçebilir; ikinci kayıt veritabanındaki
unique index'e takılır ve `DbUpdateException` atar. Bu durumda 500 yerine 409 dönüyor.

## 5. Ortak hata yönetimi

Hedef: **her** hata aynı şekilde dönsün, frontend tek tip okusun.

```json
{ "status": 404, "code": "TASK_NOT_FOUND" }
{ "status": 400, "code": "VALIDATION_ERROR", "errors": { "title": ["REQUIRED"] } }
```

### `Middleware/ApiErrors.cs`

- `ApiErrorResponse` (record): `Status`, `Code`, `Errors`. `Errors` null ise
  `JsonIgnore(WhenWritingNull)` sayesinde JSON'a hiç yazılmaz.
- `ApiErrors.CodeFor(status)`: Durum kodundan varsayılan hata kodu (401 → `UNAUTHENTICATED`,
  404 → `NOT_FOUND`, 429 → `RATE_LIMITED`, 5xx → `INTERNAL_ERROR` ...).
- `ApiErrors.WriteAsync(...)`: Hata cevabını yazan tek yardımcı.

### `Middleware/GlobalExceptionHandler.cs`

`IExceptionHandler` uygular. Yakalanmamış her exception buraya düşer:

| Exception | Cevap |
|-----------|-------|
| İstemci bağlantıyı kapattı (`OperationCanceledException`) | Cevap yazılmaz |
| `BadHttpRequestException` (413) | 413 `PAYLOAD_TOO_LARGE` |
| `BadHttpRequestException` (diğer) | 400 `INVALID_REQUEST` |
| `DbUpdateConcurrencyException` | 409 `CONCURRENCY_CONFLICT` |
| Diğer her şey | 500 `INTERNAL_ERROR` |

Stack trace sadece loga gider, istemciye asla gönderilmez (bilgi sızıntısı olmasın).
`Response.HasStarted` ise header'lar gönderilmiştir; sadece loglanır.

### `Program.cs` ayarları

| Kod | Görevi |
|-----|--------|
| `AddExceptionHandler<GlobalExceptionHandler>()` + `AddProblemDetails()` | Handler'ı kaydeder. |
| `app.UseExceptionHandler()` | Pipeline'ın **en başında**; sonraki her katmandaki exception'ı yakalar. |
| `app.UseStatusCodePages(...)` | Body'siz 4xx/5xx cevaplarını (bilinmeyen route 404, 405, 415, ileride 401/403) `{ status, code }` ile doldurur. Controller body yazdıysa dokunmaz. |
| `SuppressMapClientErrors = true` | ASP.NET kendi ProblemDetails'ini üretmesin; `UseStatusCodePages` doldursun. |
| `InvalidModelStateResponseFactory` | Bozuk JSON, yanlış tip (`"version": "abc"`), boş body → 400 `INVALID_REQUEST`. ASP.NET'in İngilizce mesajları dönmez. |

Middleware sırası önemli: istek yukarıdan aşağı, cevap aşağıdan yukarı geçer.

```text
UseExceptionHandler → UseStatusCodePages → UseHttpsRedirection
→ UseRateLimiter → UseAuthorization → MapControllers
```

## 6. Hata kodları — güncel liste

| Kod | Status | Nerede |
|-----|--------|--------|
| `VALIDATION_ERROR` | 400 | Alan hataları (`errors` dolu) |
| `INVALID_REQUEST` | 400 | Bozuk JSON / yanlış tip |
| `INVALID_CREDENTIALS` | 401 | Login |
| `UNAUTHENTICATED` / `FORBIDDEN` | 401 / 403 | Varsayılan (auth eklenince) |
| `TASK_NOT_FOUND` / `NOT_FOUND` | 404 | Görev yok / route yok |
| `METHOD_NOT_ALLOWED` | 405 | Yanlış HTTP metodu |
| `TASK_CONFLICT` / `CONCURRENCY_CONFLICT` | 409 | Concurrency |
| `ACCOUNT_LOCKED` | 423 | Login lockout |
| `RATE_LIMITED` | 429 | Rate limit |
| `INTERNAL_ERROR` | 500 | Beklenmeyen hata |
| `SERVICE_UNAVAILABLE` | 503 | Health: DB yok |

Alan hata kodları: `REQUIRED`, `MAX_LENGTH_100`, `INVALID_EMAIL`, `EMAIL_ALREADY_USED`,
`PASSWORD_TOO_SHORT`, `PASSWORD_REQUIRES_DIGIT/LOWERCASE/UPPERCASE/SPECIAL_CHARACTER`,
`MIN_1`, `RANGE_1_100`. Frontend bunları EN/TR/DE'ye çevirir.

## 7. Health endpoint'i — DB kontrolü

`GET /api/health` artık veritabanını da kontrol ediyor:

```csharp
databaseIsUp = await _db.Database.CanConnectAsync(cancellationToken);
```

- DB erişilebilir: 200 `{ status: "ok", application, database: "ok", time }`.
- DB kapalı: 503 `SERVICE_UNAVAILABLE`. Docker healthcheck bunu kullanacak.
- `CancellationToken`: İstemci bağlantıyı kapatırsa DB denemesi de iptal olur;
  ASP.NET bunu otomatik `HttpContext.RequestAborted`'a bağlar.
- `catch (Exception ex) when (ex is not OperationCanceledException)`: İptal
  durumunu hata sayıp loglamamak için filtre.
- `ILogger<HealthController>`: DI ile gelen logger; hata loglanır, istemciye detay gitmez.

## 8. Concurrency: `Version` (xmin)

Problem: İki kullanıcı aynı görevi açar. A kaydeder, sonra B kaydeder; B, A'nın
değişikliğini fark etmeden ezer (lost update).

Çözüm: optimistic concurrency. Her görevin bir sürüm numarası var; güncellemede
"benim gördüğüm sürüm hâlâ bu mu?" diye kontrol edilir.

```csharp
public uint Version { get; set; }               // TaskItem
task.Property(item => item.Version).IsRowVersion();  // AppDbContext
```

Npgsql, `uint` + `IsRowVersion` görünce PostgreSQL'in sistem sütunu **`xmin`**'i
kullanır. Migration (`AddTaskVersionAndCreatedAtIndex`): `xmin` (`xid` tipi)
eşlemesi ve `IX_Tasks_CreatedAt` index'i. `xmin` her satır güncellemesinde
PostgreSQL tarafından otomatik değişir; biz elle artırmayız.

PATCH akışı:

```csharp
_db.Entry(task).Property(item => item.Version).OriginalValue = request.Version!.Value;
task.Title = request.Title!.Trim();
await _db.SaveChangesAsync();   // UPDATE ... WHERE "Id" = @id AND xmin = @version
```

- İstemci son okuduğu `version`'ı gönderir (zorunlu; yoksa 400 `REQUIRED`).
- `OriginalValue`'ya istemcinin sürümünü koyuyoruz; EF Core `WHERE xmin = ...` üretir.
- Arada başkası güncellediyse 0 satır etkilenir → `DbUpdateConcurrencyException` → 409 `TASK_CONFLICT`.
- Frontend 409'da görevi yeniden çekip kullanıcıya göstermeli.

Bütün görev cevaplarında artık `version` alanı var.

## 9. Görevler: sayfalama, projection, toplu silme

**Sayfalama** — `GET /api/tasks?page=1&pageSize=20`:

```csharp
var totalCount = await query.CountAsync();
var items = await query
    .OrderByDescending(item => item.CreatedAt)
    .ThenBy(item => item.Id)
    .Skip((page - 1) * pageSize)
    .Take(pageSize)
    ...
return Ok(new { items, page, pageSize, totalCount });
```

- `page < 1` → `MIN_1`; `pageSize` 1–100 dışı → `RANGE_1_100` (`MaxPageSize = 100`).
- `ThenBy(Id)`: Aynı `CreatedAt`'e sahip kayıtlar sayfalar arasında kaymasın diye sabit sıra.
- `CreatedAt` index'i bu sıralamayı hızlandırır.
- `totalCount`, frontend'in sayfa sayısını hesaplaması için.

**Projection (`Select`):** Entity'yi doğrudan döndürmek yerine sadece gereken
alanlar seçiliyor. SQL sadece o sütunları çeker; ileride entity'ye eklenen gizli
bir alan yanlışlıkla cevaba sızmaz.

**Silme:**

```csharp
var deletedCount = await _db.Tasks.Where(item => item.Id == id).ExecuteDeleteAsync();
```

Önce okuyup sonra silmek yerine tek `DELETE` sorgusu. Etkilenen satır 0 ise 404.

## 10. Config ve environment variable'lar (5 Aralık)

Detay ve tam tablo: `docs/env-variables.md`.

Config kaynakları (sonraki öncekini ezer):

```text
appsettings.json → appsettings.{Environment}.json → user-secrets (Development) → environment variable
```

Env değişkeninde `__` = config'de `:`. Örnek: `Jwt__Secret` ⇔ `Jwt:Secret`.

`.env` düz isim kullanır (`JWT_SECRET`); compose bunları backend'e `Jwt__Secret`
olarak verir. Bu eşlemeyi D (DevOps) compose'a yazacak.

`Options/` klasörü — Options pattern:

| Sınıf | Bölüm | Kurallar |
|-------|-------|----------|
| `JwtOptions` | `Jwt` | `Secret` zorunlu, en az 32 karakter; `ExpiresMinutes` 1–1440, varsayılan 60 |
| `SmtpOptions` | `Smtp` | `Host` zorunlu; `Port` 1–65535; `From` zorunlu, geçerli e-posta |
| `SeedOptions` | `Seed` | `AdminEmail`, `AdminPassword` opsiyonel |

```csharp
builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();
```

- `BindConfiguration`: Config'teki `Jwt:*` değerlerini sınıfa doldurur.
- `ValidateDataAnnotations`: `[Required]`, `[MinLength]` kurallarını uygular.
- `ValidateOnStart`: Kontrol uygulama açılırken yapılır. Secret yoksa uygulama hiç
  açılmaz (`OptionsValidationException`); hata ilk login'de değil, hemen görülür.
- Kullanım (ileride): controller/servis constructor'ında `IOptions<JwtOptions>`.

`appsettings.Development.json` sadece secret olmayan lokal varsayılanları içerir
(SMTP `localhost:1025`, JWT süresi). Secret'lar asla `appsettings`'e yazılmaz.

Lokal geliştirme için bir kez:

```bash
cd backend/TeamFlow.Api
dotnet user-secrets set "Jwt:Secret" "$(openssl rand -base64 48)"
```

## 11. JWT nedir? (kısa)

Login sonrası sunucunun verdiği imzalı kimlik kartı: `header.payload.signature`.

- **Payload** (claim'ler): kullanıcı id, e-posta, global rol, `exp` (bitiş). Şifreli **değil**, herkes okuyabilir.
- **Signature**: header + payload'un `Jwt:Secret` ile HMAC-SHA256 imzası. Güvenliği sağlayan tek şey bu.
- Secret ele geçerse herkes `SITE_ADMIN` token'ı üretebilir. Bu yüzden git'e girmez ve en az 32 karakter (256 bit).
- Plan: token httpOnly + Secure + SameSite cookie'de; JavaScript okuyamaz (XSS koruması). localStorage kullanılmaz.

Sonraki adımda login, `IOptions<JwtOptions>` ile token üretip cookie'ye yazacak;
`AddAuthentication().AddJwtBearer(...)` da token'ı cookie'den okuyup aynı secret ile doğrulayacak.

## 12. Kodda göze çarpan tutarsızlıklar (ileride düzelt)

- Register'daki 409 cevabı `code = "VALIDATION_ERROR"` kullanıyor; 409 için `EMAIL_ALREADY_USED`
  veya `CONFLICT` daha tutarlı olur. Diğer duplicate durumu 400 dönüyor; ikisi aynı olmalı.
- Controller'lar hataları anonim nesneyle (`new { status, code }`) yazıyor; `ApiErrorResponse` record'u
  kullanılırsa şekil tek yerden garanti edilir.
- Concurrency kodları iki farklı: controller `TASK_CONFLICT`, global handler `CONCURRENCY_CONFLICT`.
  Frontend iki kodu da çevirmeli ya da birleştirilmeli.
- Login'de kilit kontrolü parola kontrolünden önce: kilitli hesaba yanlış parolayla da 423 dönüyor.
  Bu, e-postanın kayıtlı olduğunu ele verir (küçük enumeration riski).
- `TaskItem.Status` string (`"TODO"`); plan enum istiyor (`TODO | IN_PROGRESS | DONE`).
- Validasyonlar elle yazılmış (`Dictionary` + if); plan FluentValidation'a geçmeyi öngörüyor.
- Yorum satırına alınmış eski kodlar (`AuthController`, `TaskController`, `AppDbContext`) temizlenebilir.

## 13. Güncel durum

Var:

- Register (alan bazlı validasyon, Identity hata eşlemesi, race → 409).
- Login (parola doğrulama, lockout, rate limit, timing koruması).
- Ortak hata formatı, global exception handler, status code pages.
- Health (DB kontrolü, 503).
- Task CRUD: sayfalama, projection, `xmin` concurrency, toplu silme.
- Config: Options pattern + env variable + açılışta doğrulama.

Yok:

- JWT üretimi, cookie, `AddAuthentication`, logout, `/api/auth/me`.
- Endpoint koruması (`[Authorize]`), global/org rolleri, policy'ler.
- Organization, Project; Task'ın proje/kullanıcı ilişkileri.
- FluentValidation, `sortBy` whitelist, Tests projesi.
- Backend Dockerfile, nginx/TLS, mailpit, `ForwardedHeaders`.

Sıradaki: JWT cookie (`A-backend.md:30`).
