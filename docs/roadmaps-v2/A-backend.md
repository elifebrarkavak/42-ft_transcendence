# Roadmap A – Backend + Tech Lead (v2)

**Kişi:** Samet
**Alan:** `backend/TeamFlow.Api/` (API + DB), `docs/api-contract.md`
**Takım rolü:** Tech Lead / Architect (mimari kararlar, API sözleşmesi, kritik code review)
**Modüller:** Framework (B ile), Standard User Management (C ile), Advanced Permissions (B, C ile), Organization System (B ile), ORM, Advanced Search (B ile), GDPR (D ile)
**Tahmini yük:** ~25%

> v2'de A'dan alınanlar: Dockerfile ve healthcheck (D), seed içeriği (D), şema diyagramı (D), yetki matrisi / 409 / izolasyon testlerinin çoğu (D, Playwright), bonuslar (ortak havuz). A sadece **API ve veritabanına** odaklanır.

---

## Faz 0 – Altyapı (Hafta 1)

- [x] ASP.NET Core Web API projesi, EF Core + Npgsql, PostgreSQL bağlantısı
- [x] Swagger / OpenAPI
- [ ] `docs/api-contract.md`: tüm endpoint'ler, DTO'lar, enum'lar, hata kodları, sayfalama formatı → **ekibe teslim, kilitle**
- [x] `GET /api/health`
- [x] `data/` → `Data/` klasör rename (namespace'lerle birlikte)
- [x] Global exception handling middleware → ProblemDetails formatı (`{ status, code, errors }`)
- [ ] Config'i environment variable'lardan oku (connection string, JWT secret, SMTP) → değişken isimlerini D'ye ver
- [ ] Başlangıçta migration'ları otomatik uygula

**Bitti tanımı:** Contract merge edildi, `/api/health` 200 dönüyor, hata formatı tek tip.

## Faz 1 – Auth + User (Hafta 2–3)

- [x] Identity ile `POST /api/auth/register`, `POST /api/auth/login`
- [ ] User alanları: `name`, `avatarUrl`, `siteRole`, `lastSeenAt`, `createdAt`, `updatedAt` (migration)
- [ ] JWT → **httpOnly + Secure + SameSite** cookie
- [ ] `POST /api/auth/logout`, `GET /api/auth/me`
- [ ] Login'e rate limiting (`RateLimiter`)
- [ ] `GET /api/users/{id}`, `PUT /api/users/me`, `GET /api/users/search?q=`
- [ ] `POST /api/users/me/avatar` (png/jpg/webp, max 2 MB, içerik kontrolü), `DELETE /api/users/me/avatar`
- [ ] Friendship entity + unique `(requesterId, addresseeId)`
- [ ] `GET /api/friends` (online dahil), `GET /api/friends/requests`, `POST /api/friends/requests`, `POST /api/friends/requests/{id}/accept`, `DELETE /api/friends/{userId}`
- [ ] `LastSeen` middleware: `lastSeenAt` en fazla dakikada bir; son 2 dk = online
- [ ] FluentValidation kurulumu + auth / profil validator'ları

**Bitti tanımı:** Cookie ile login, profil + avatar, arkadaş + online durumu çalışıyor. Parola hiçbir cevapta yok.

## Faz 2 – Organization (Hafta 3–4)

- [ ] `Organization`, `OrganizationMember`, unique `(userId, organizationId)`, index `OrganizationMembers(userId)`
- [ ] Org oluşturma + oluşturanı ADMIN ekleme **tek transaction**
- [ ] `GET/POST /api/organizations`, `GET/PUT/DELETE /api/organizations/{id}` (cascade)
- [ ] `GET/POST /api/organizations/{id}/members`, `PUT/DELETE /api/organizations/{id}/members/{userId}`
- [ ] Son ADMIN çıkarılamaz / rolü düşürülemez
- [ ] Listeler sadece kullanıcının üye olduğu org'lar

## Faz 3 – Permissions (Hafta 4–5)

- [ ] Global rol `SITE_ADMIN` / `USER`, JWT claim, `[Authorize(Roles = "SITE_ADMIN")]`
- [ ] Seed: ilk SITE_ADMIN (`SEED_ADMIN_EMAIL`, `SEED_ADMIN_PASSWORD`)
- [ ] `IAuthorizationHandler` + policy'ler `OrgMember`, `OrgManager`, `OrgAdmin` (rol `OrganizationMembers`'tan)
- [ ] `GET /api/admin/users`, `GET/PUT/DELETE /api/admin/users/{id}`, `PUT /api/admin/users/{id}/role`
- [ ] `/api/auth/me`'ye `siteRole`, org detayına "benim rolüm"

**Bitti tanımı:** Plan Bölüm 6.2'deki yetki matrisi backend'de zorlanıyor (D'nin testleri geçiyor).

## Faz 4 – Project + Task (Hafta 5–6)

- [ ] `Project` entity (+ `xmin`)
- [ ] `GET/POST /api/organizations/{orgId}/projects`, `GET/PUT/DELETE /api/projects/{id}`
- [ ] `Task` entity'yi tamamla: `priority`, `deadline`, `projectId`, `assignedUserId`, `createdByUserId`, `xmin`
- [ ] `POST /api/projects/{projectId}/tasks`, `GET/PUT/DELETE /api/tasks/{id}`, `PATCH /api/tasks/{id}/status`
- [ ] İş kuralları: assignee aynı org'da; MEMBER sadece kendi task'ının `status`'u; `deadline` oluştururken geçmiş olamaz
- [ ] `DbUpdateConcurrencyException` → `409 Conflict`
- [ ] OnDelete: Org → Project → Task cascade; User → Task assigned / createdBy SetNull
- [ ] Index'ler: `Tasks(projectId)`, `Tasks(assignedUserId)`, `Tasks(status)`, `Tasks(deadline)`

## Faz 5 – Search (Hafta 6–7)

- [ ] `GET /api/tasks?search=&status=&priority=&assignedUserId=&projectId=&sortBy=&sortDir=&page=&pageSize=`
- [ ] Daima kullanıcının org'larıyla sınırlı
- [ ] `search`: title + description `ILIKE`; `sortBy` whitelist; `pageSize` ≤ 100; geçersiz → 400
- [ ] Response `{ items, page, pageSize, totalCount }` (admin user listesi de aynı)

## Faz 6 – GDPR + Email (Hafta 7–8)

- [ ] SMTP email servisi (ayarlar env'den); şablon metinleri C'den (3 dil)
- [ ] `GET /api/me/export` → JSON + bilgilendirme emaili
- [ ] `AccountDeletionRequests` (tek kullanımlık, 1 saat geçerli token)
- [ ] `POST /api/me/delete-request` (parola + email), `POST /api/me/delete-confirm { token }` + "hesabınız silindi" emaili
- [ ] Tek ADMIN olan kullanıcının silinmesi engellenir (hata kodu)

## Faz 7 – Hata kodları (Hafta 8)

- [ ] Tüm hata kodları `api-contract.md`'de tam (C çeviriler için kullanır)
- [ ] Her endpoint için validator tamam (frontend limitleriyle aynı)

## Faz 8 – Bonus havuzu (Hafta 9) – sadece ana 14 puan bittiyse

- [ ] OAuth 2.0 backend (Identity external login)
- [ ] Import / Export endpoint'leri (JSON / CSV, validasyon, bulk)

## Faz 9 – Cilalama (Hafta 10)

- [ ] D'nin hazırladığı seed içeriğini koda dök
- [ ] `TeamFlow.Tests` – sadece kritik birkaç xUnit testi (örn. son ADMIN kuralı, deadline kuralı, permission handler)
- [ ] D'nin şema diyagramını kontrol et
- [ ] README: Individual Contributions (A), backend modül açıklamaları

---

## Bağımlılıklar

| Ne | Kimden / Kime | Ne zaman |
|----|---------------|----------|
| API contract | → B, C, D | Hafta 1 sonu |
| Env değişken isimleri | → D | Hafta 1 |
| Auth cookie + `/me` | → B | Hafta 2 |
| Hata kodu listesi | → C | Her faz sonu |
| Seed içeriği | ← D | Hafta 3 |
| Email şablon metinleri | ← C | Faz 6 öncesi |
| API testleri (yetki, 409, izolasyon) | ← D | Faz 3–4'ten itibaren |

## Evaluation savunma notları

- JWT neden cookie'de (XSS), neden CORS gerekmiyor (nginx, aynı origin)
- Resource-based authorization neden gerekli (rol org'a göre değişir)
- `xmin` ile optimistic concurrency
- PBKDF2 + salt (Identity)
- Online status'un WebSocket olmadan hesaplanması
- Search'te veri izolasyonu
