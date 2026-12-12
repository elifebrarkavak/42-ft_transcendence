# 03 — Genel özet: şu ana kadar backend (6 Aralık 2026)

Not 01 (temeller) ve 02 (login, hata yönetimi, concurrency, config) üzerine;
JWT cookie, me/logout ve User alanlarıyla birlikte bütün tablo.

## 1. Klasör yapısı

```text
backend/TeamFlow.Api/
├── Controllers/   AuthController, HealthController, TaskController
├── Domain/        ApplicationUser, SiteRole, TaskItem
├── Data/          AppDbContext + Migrations/
├── Dtos/          Register/Login/CreateTask/UpdateTask istekleri
├── Options/       JwtOptions, SmtpOptions, SeedOptions
├── Services/      JwtTokenService
├── Middleware/    ApiErrors, GlobalExceptionHandler
└── Program.cs     servis kayıtları + istek pipeline'ı
```

## 2. Uygulama açılışı ve istek yolculuğu (`Program.cs`)

Açılışta:

1. Config okunur, `ValidateOnStart` ile doğrulanır. Secret eksikse uygulama **açılmaz**.
2. `db.Database.Migrate()` bekleyen migration'ları uygular (boş DB'de tablolar oluşur).

Her istek sırayla:

```text
UseExceptionHandler   → beklenmeyen exception → 500 INTERNAL_ERROR
UseStatusCodePages    → body'siz 404/405/401 → { status, code }
UseHttpsRedirection
UseRateLimiter        → login: IP başına dakikada 5
UseAuthentication     → cookie'deki JWT'yi okur, User'ı belirler
UseAuthorization      → [Authorize] varsa ve login yoksa 401
MapControllers        → controller metodu
```

## 3. Config ve secret'lar

Kaynak sırası (sonraki öncekini ezer):

```text
appsettings.json → appsettings.Development.json → user-secrets → environment variable
```

| Ayar | Lokal (`dotnet run`) | Docker |
|------|----------------------|--------|
| DB bağlantısı | user-secrets `ConnectionStrings:DefaultConnection` | `.env` `POSTGRES_*` → compose kurar |
| JWT secret | user-secrets `Jwt:Secret` | `.env` `JWT_SECRET` |
| SMTP | `appsettings.Development.json` (localhost:1025) | `.env` `SMTP_*` |

- Env değişkeninde `__` = config'te `:` (`Jwt__Secret` ⇔ `Jwt:Secret`).
- Eşleme tablosu (D için): `docs/env-variables.md`.
- `dotnet run` kökteki `.env`'i okumaz. Lokal secret bir kez:

```bash
cd backend/TeamFlow.Api
dotnet user-secrets set "Jwt:Secret" "$(openssl rand -base64 48)"
```

Secret yoksa açılışta görülen hata:

```text
OptionsValidationException: ... 'JwtOptions' members: 'Secret' with the error: 'The Secret field is required.'
```

## 4. Veritabanı

| Tablo | Alanlar |
|-------|---------|
| `AspNetUsers` | Identity alanları + `Name`, `AvatarUrl`, `SiteRole` (`"USER"` / `"SITE_ADMIN"`), `LastSeenAt`, `CreatedAt`, `UpdatedAt` |
| `Tasks` | `Id`, `Title`, `Status` (`"TODO"`), `CreatedAt`, `Version` (= PostgreSQL `xmin`) |
| Diğer Identity tabloları | roller, claim'ler, token'lar (çoğu henüz kullanılmıyor) |

Migration'lar: `InitialTasks`, `AddIdentity`, `AddTaskVersionAndCreatedAtIndex`, `AddUserProfileFields`.

- `SiteRole` enum'u DB'de **metin** olarak saklanır (`HasConversion<string>()`): psql'de okunur, enum sırası değişse veri bozulmaz.
- `UpdatedAt` otomatik değişmez; profil güncelleyen endpoint'ler elle set eder (lockout / lastSeen güncellemeleri saymasın).

**Migration kuralı:** Dosyayı `dotnet ef migrations add <Ad> --output-dir Data/Migrations` üretir.
`.cs` dosyası okunur; mevcut satırları etkileyen `nullable: false` sütunlarda EF'in varsayılan
değeri genelde yanlıştır, elle düzeltilir. `AddUserProfileFields`'te iki elle düzeltme yapıldı:

```csharp
defaultValue: "USER"   // EF "" koymuştu → mevcut kullanıcılar USER olur
migrationBuilder.Sql("UPDATE \"AspNetUsers\" SET \"UpdatedAt\" = \"CreatedAt\";"); // 0001-01-01 kalmasın
```

`Designer.cs` ve `ModelSnapshot` dosyalarına elle dokunulmaz.

## 5. Auth

### Register — `POST /api/auth/register`

```text
Alan kontrolü (REQUIRED, MAX_LENGTH_100, INVALID_EMAIL) → hata → 400
→ UserManager.CreateAsync (PBKDF2 hash + kayıt)
→ Identity hataları alan kodlarına (PASSWORD_TOO_SHORT, EMAIL_ALREADY_USED ...)
→ 201 { id, name, email }          register oturum AÇMAZ
```

### Login — `POST /api/auth/login`

```text
E-postayla bul → yoksa sahte hash doğrula (süre farkı olmasın) → 401 INVALID_CREDENTIALS
→ kilitli mi? → 423 ACCOUNT_LOCKED
→ parola yanlış → sayaç +1 (5 yanlış = 5 dk kilit) → 401
→ JWT üret → cookie yaz → 200 { id, name, email, avatarUrl, siteRole }
```

### JWT

Yapısı `header.payload.signature`.

- **Payload** (`Services/JwtTokenService.cs`): `sub` (id), `email`, `name`, `role`, `exp`. Şifreli **değil**; herkes okuyabilir, gizli bilgi konmaz.
- **Signature**: HMAC-SHA256, `Jwt:Secret` ile. Secret'ı bilmeyen geçerli token üretemez → secret git'e girmez, en az 32 karakter.

### Cookie — `teamflow_token`

| Ayar | Neden |
|------|-------|
| `HttpOnly` | JavaScript okuyamaz → XSS ile çalınamaz |
| `Secure` | Sadece HTTPS'te gönderilir (Chrome/curl `http://localhost`'u istisna sayar) |
| `SameSite=Strict` | Başka siteden gelen isteğe eklenmez → CSRF koruması |
| `Expires` | `Jwt:ExpiresMinutes` (60 dk) |

Token JSON cevabında **dönmez**, localStorage'a yazılmaz.

Doğrulama (`Program.cs`): JwtBearer token'ı `Authorization` header yerine cookie'den okur
(`OnMessageReceived`). `MapInboundClaims = false` → claim adları `sub`, `role` olarak kalır;
`RoleClaimType = "role"` → ileride `[Authorize(Roles = "SITE_ADMIN")]` doğrudan çalışır.

### Me ve logout

- `GET /api/auth/me`: login varsa 200 + kullanıcı (DB'den güncel). Login yoksa **204** (401 değil: 4xx Chrome console'a hata düşer; console'da sıfır hata zorunlu). Token geçerli ama kullanıcı silinmişse cookie silinir + 204.
- `POST /api/auth/logout`: cookie'yi aynı Path/Secure/SameSite ile siler → 204. Login'siz çağrı da 204.
- **Sınır:** JWT stateless. Logout cookie'yi siler ama kopyalanmış token süresi dolana kadar geçerli kalır. Sunucu tarafı iptal listesi yok (basitlik). Savunmada söylenecek.

### Rate limit ve lockout farkı

- **Rate limit:** IP'ye bakar (bir IP'den çok istek) → 429 + `Retry-After`.
- **Lockout:** hesaba bakar (bir hesaba çok yanlış parola) → 423.

## 6. Görevler — `/api/tasks` (login zorunlu, `[Authorize]`)

| İstek | Davranış |
|-------|----------|
| `POST` | 201 + `Location` |
| `GET ?page=&pageSize=` | `{ items, page, pageSize, totalCount }`, pageSize ≤ 100 |
| `GET /{id}` | 200 / 404 `TASK_NOT_FOUND` |
| `PATCH /{id}` | `title` + `version` zorunlu; çakışma → 409 `CONCURRENCY_CONFLICT` |
| `DELETE /{id}` | 204 / 404 |

**Optimistic concurrency:** İstemci son gördüğü `version`'ı yollar → EF `WHERE xmin = version` →
arada biri değiştirdiyse 0 satır → `DbUpdateConcurrencyException` → 409.

Şu an `GET /api/tasks` **tüm** görevleri döner (görevlerin sahibi/org'u yok). Faz 4'te kullanıcının
org'larıyla sınırlanmalı (veri izolasyonu).

## 7. Hata formatı

```json
{ "status": 400, "code": "VALIDATION_ERROR", "errors": { "email": ["REQUIRED"] } }
{ "status": 401, "code": "UNAUTHENTICATED" }
```

Backend metin değil kod döner; frontend 3 dile çevirir. Stack trace istemciye gitmez.
Kod listesi: not 02, bölüm 6.

## 8. Roadmap durumu

- **Faz 0:** tamam.
- **Faz 1 bitenler:** register/login, User alanları, JWT cookie, rate limit, me/logout.
- **Faz 1 kalanlar:** `/api/users/...` profil, avatar, arkadaşlık, LastSeen middleware, FluentValidation.

## 9. Açık küçük iyileştirmeler (`/optimize` çıktısı)

- Register'a da rate limit (`[EnableRateLimiting("login")]`): PBKDF2 CPU'yu yorar, spam kayıt.
- `catch (DbUpdateException)` sadece unique ihlali olsun: `when (ex.InnerException is PostgresException { SqlState: "23505" })`.
- Login'de önce parola, sonra kilit kontrolü (kilitli hesap e-postanın varlığını ele vermesin).
- (Düşük) `JwtTokenService` singleton + anahtar bir kez oluşturulsun.
