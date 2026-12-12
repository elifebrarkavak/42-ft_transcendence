# TeamFlow – Project / Task Management Platform (v2)

> Bu doküman `teamflow_project_plan.md` dosyasının **ft_transcendence subject v21.2**'ye göre güncellenmiş halidir.
> Her bölümde subject'in istediği ama ilk planda eksik kalan noktalar **⚠️ Subject gereksinimi** notuyla işaretlenmiştir.

---

## 0. v1 → v2 Değişiklik Özeti

| # | Konu | v1 | v2 (subject'e göre) |
|---|------|----|---------------------|
| 1 | HTTPS | Sadece diyagramda | Nginx reverse proxy + TLS zorunlu |
| 2 | Online status | Yok | Arkadaşların online durumu (`LastSeenAt`) |
| 3 | Avatar | Var | Default avatar + upload validasyonu |
| 4 | Advanced Permissions | Sadece org rolleri | Global rol (SiteAdmin) + kullanıcı CRUD paneli eklendi |
| 5 | GDPR | Export + delete | + Confirmation email (Mailpit/SMTP) |
| 6 | Concurrency | Yok | Optimistic concurrency, 409 Conflict |
| 7 | Validation | Yok | Frontend + backend validasyon zorunlu |
| 8 | Secrets | Yok | `.env` (git-ignored) + `.env.example` |
| 9 | Privacy Policy / ToS | Yok | Zorunlu sayfalar (yoksa proje reddedilir) |
| 10 | Takım rolleri | Yok | PO / PM / Tech Lead / Developers |
| 11 | README | Yok | Subject'in istediği tüm bölümler |
| 12 | Console | Yok | Chrome console'da hiçbir warning/error olmamalı |
| 13 | Docker | frontend, backend, postgres | + nginx, mailpit |

---

## 1. Proje Özeti

**TeamFlow**, ekiplerin projelerini ve görevlerini tek bir platform üzerinden yönetebildiği web tabanlı bir **Project / Task Management Platform**'dur. Trello / Jira'nın sade bir versiyonu olarak düşünülebilir.

Kullanıcılar:

- Kayıt olabilir, giriş / çıkış yapabilir.
- Profilini ve avatarını yönetebilir.
- Arkadaş ekleyip çıkarabilir, arkadaşlarının online durumunu görebilir.
- Organizasyon oluşturabilir veya organizasyona eklenebilir.
- Organizasyon içinde farklı rollere sahip olabilir.
- Proje ve görev oluşturabilir, görevleri ekip üyelerine atayabilir.
- Görevlerin durumunu, önceliğini ve son tarihini yönetebilir.
- Görevleri arayabilir, filtreleyebilir, sıralayabilir ve sayfalayabilir.
- Uygulamayı en az 3 dilde kullanabilir.
- Kendi verilerini indirebilir veya hesabını silebilir (GDPR).

Temel hiyerarşi:

```text
User
  ↓
Organization (OrganizationMember + Role)
  ↓
Project
  ↓
Task
```

---

## 2. Takım Organizasyonu

> ⚠️ **Subject gereksinimi:** Roller atanmalı ve README'de belgelenmeli. Evaluation sırasında rollerin nasıl dağıtıldığı, işin nasıl bölündüğü ve iletişimin nasıl yapıldığı sorulacak.

| Rol | Sorumluluk | Kişi |
|-----|-----------|------|
| Product Owner (PO) | Backlog, öncelikler, tamamlanan işin onayı | TBD |
| Project Manager (PM) | Toplantılar, takip, blocker yönetimi | TBD |
| Tech Lead / Architect | Mimari, stack kararları, kritik code review | TBD |
| Developers (herkes) | Feature geliştirme, review, test, dokümantasyon | Hepsi |

İş dağılımı (öneri):

| Alan | Kişi |
|------|------|
| Backend (API, DB, Auth, Permissions, GDPR) | Samet |
| Frontend (sayfalar, i18n, design system) | TBD |
| DevOps (Docker, nginx, TLS) + browser testleri | TBD |

Çalışma pratikleri:

- **Task takibi:** GitHub Issues + GitHub Projects (board).
- **İletişim:** Discord / Slack.
- **Toplantı:** Haftalık sync.
- **Code review:** Her PR'ı en az 1 kişi review eder.
- **Git:** Feature branch'ler, küçük PR'lar, anlamlı commit mesajları (`feat:`, `fix:`, `docs:` ...).

> ⚠️ Repo'da **tüm üyelerin commit'leri** görünmeli ve iş dağılımı commit geçmişinden anlaşılmalı.

---

## 3. Mandatory Gereksinimler Kontrol Listesi

Bunlardan biri eksikse proje **reddedilir**:

- [ ] Frontend + backend + database olan bir web uygulaması
- [ ] Git, anlamlı commit'ler, tüm üyelerden commit
- [ ] Tek komutla çalışan container yapısı (`docker compose up --build`)
- [ ] Google Chrome'un son stable sürümüyle uyumlu
- [ ] Browser console'da **hiçbir** JS warning/error yok
- [ ] **Privacy Policy** ve **Terms of Service** sayfaları (footer'dan erişilebilir, içerikleri gerçek)
- [ ] Multi-user desteği: eşzamanlı kullanıcılar, race condition yok
- [ ] Responsive ve erişilebilir frontend
- [ ] CSS framework (Tailwind CSS)
- [ ] `.env` git-ignored, `.env.example` mevcut
- [ ] Net DB şeması ve ilişkiler
- [ ] Email + password ile güvenli auth (hash + salt)
- [ ] Tüm formlar **hem frontend hem backend**'de validate edilir
- [ ] Browser'dan backend'e tüm bağlantılar **HTTPS**
- [ ] README.md (bkz. Bölüm 17)

---

## 4. Kullanıcı Sistemi

### Model

```text
User (ASP.NET Core Identity – IdentityUser<Guid> genişletilir)
- id
- name
- email
- passwordHash          (Identity yönetir)
- avatarUrl             (null ise default avatar)
- siteRole              (USER | SITE_ADMIN)
- lastSeenAt            (online status için)
- createdAt
- updatedAt
```

```text
Friendship
- id
- requesterId
- addresseeId
- status                (PENDING | ACCEPTED)
- createdAt
```

### Özellikler

- Kayıt, giriş, çıkış
- Profil görüntüleme ve düzenleme
- Avatar upload; avatar yoksa **default avatar** gösterilir
  - Backend'de dosya tipi (png/jpg/webp), boyut (örn. max 2 MB) ve içerik kontrolü
- Arkadaşlık isteği gönderme, kabul etme, silme, arkadaş listesi
- Arkadaşların **online status** bilgisi

> ⚠️ **Subject gereksinimi:** Standard User Management modülü "users can add other users as friends **and see their online status**" diyor.
>
> Çözüm (WebSocket gerekmez): Authenticated her istekte middleware `lastSeenAt` alanını günceller (DB'yi yormamak için en fazla dakikada bir). `lastSeenAt` son 2 dakika içindeyse kullanıcı **online** sayılır. Frontend arkadaş listesini periyodik olarak yeniler (örn. 30 sn).

Şifreler asla açık metin olarak tutulmaz. ASP.NET Core Identity PBKDF2 ile salt'lı hash üretir.

---

## 5. Organization Sistemi

```text
Organization
- id
- name
- ownerId
- createdAt
- updatedAt
```

```text
OrganizationMember
- id
- userId
- organizationId
- role          (ADMIN | MANAGER | MEMBER)
- joinedAt
UNIQUE(userId, organizationId)
```

İşlemler:

- Organization oluşturma (oluşturan kişi otomatik ADMIN olur)
- Organization bilgilerini görüntüleme ve düzenleme
- Organization silme
- Kullanıcı ekleme (email ile)
- Kullanıcı çıkarma
- Kullanıcıya rol verme / rolünü değiştirme

İş kuralları:

- Organizasyonun **son ADMIN**'i çıkarılamaz ve rolü düşürülemez.
- Organization silinince projeleri ve task'ları da silinir (cascade). Silmeden önce onay istenir.

---

## 6. Rol ve Yetkilendirme Sistemi

> ⚠️ **Subject gereksinimi (Advanced Permissions – Major):**
> - View, edit, and delete users (CRUD)
> - Roles management (admin, user, guest, moderator, etc.)
> - Different views and actions based on user role
>
> v1'deki roller sadece organizasyon içindeydi. Modülün kabul edilmesi için **iki katmanlı** rol sistemi kullanılır.

### 6.1 Global (site) roller

| Rol | Yetkiler |
|-----|----------|
| `SITE_ADMIN` | Tüm kullanıcıları listeleme, görüntüleme, düzenleme, silme; kullanıcılara site rolü verme. Admin paneli görür. |
| `USER` | Normal kullanıcı |

İlk SITE_ADMIN seed data ile oluşturulur.

### 6.2 Organizasyon rolleri

| İşlem | ADMIN | MANAGER | MEMBER |
|-------|:-----:|:-------:|:------:|
| Organization düzenle / sil | ✅ | ❌ | ❌ |
| Üye ekle / çıkar / rol değiştir | ✅ | ❌ | ❌ |
| Project oluştur / düzenle | ✅ | ✅ | ❌ |
| Project sil | ✅ | ❌ | ❌ |
| Projeleri görüntüle | ✅ | ✅ | ✅ |
| Task oluştur / ata / tüm alanları düzenle | ✅ | ✅ | ❌ |
| Task sil | ✅ | ❌ | ❌ |
| Kendine atanmış task'ın `status` alanını değiştir | ✅ | ✅ | ✅ |

**Different views:** Frontend, kullanıcının rolüne göre butonları ve menüleri gösterir veya gizler (örn. MEMBER "Delete" butonu görmez, SITE_ADMIN "Admin Panel" linkini görür). Asıl güvenlik **her zaman backend'de** sağlanır.

### 6.3 Backend implementasyonu

Rol organizasyona göre değiştiği için (aynı kişi bir organizasyonda ADMIN, diğerinde MEMBER olabilir) JWT içindeki role claim'leri yeterli değildir.

- Global rol: JWT claim + `[Authorize(Roles = "SITE_ADMIN")]`
- Org rolleri: **resource-based authorization**. Custom `IAuthorizationHandler`, isteğin ait olduğu organizasyon için `OrganizationMembers` tablosundan rolü okur.
  - Policy'ler: `OrgMember`, `OrgManager`, `OrgAdmin`

Task akışı:

```text
TODO → IN_PROGRESS → DONE
```

---

## 7. Project Modeli

```text
Project
- id
- name
- description
- organizationId
- createdByUserId
- createdAt
- updatedAt
```

---

## 8. Task Modeli

```text
Task
- id
- title
- description
- status            (TODO | IN_PROGRESS | DONE)
- priority          (LOW | MEDIUM | HIGH)
- deadline          (UTC, nullable)
- projectId
- assignedUserId    (nullable)
- createdByUserId   (nullable – kullanıcı silinirse)
- createdAt
- updatedAt
- version           (concurrency token – Postgres xmin)
```

İş kuralları:

- `assignedUserId` aynı organizasyonun üyesi olmalı.
- MEMBER sadece kendine atanmış task'ın `status` alanını değiştirebilir.
- `title` zorunlu, uzunluk limitli. `deadline` geçmiş bir tarih olamaz (oluşturma sırasında).

---

## 9. Multi-user ve Concurrency

> ⚠️ **Subject gereksinimi:** Birden fazla kullanıcı aynı anda aktif olabilmeli; veri bozulması ve race condition olmamalı.

- **Optimistic concurrency:** Task ve Project güncellemelerinde EF Core concurrency token (Postgres `xmin`) kullanılır. İki kullanıcı aynı task'ı aynı anda güncellerse ikincisi `409 Conflict` alır, frontend "Bu kayıt başkası tarafından değiştirildi, yenileyin" mesajı gösterir.
- **Unique constraint'ler:** `User.email`, `OrganizationMember(userId, organizationId)`, `Friendship(requesterId, addresseeId)`.
- **Transaction:** Organization oluşturma + owner'ı ADMIN olarak ekleme tek transaction içinde yapılır.
- **Güncellik:** WebSocket kullanılmadığı için frontend, açık sayfalarda veriyi periyodik olarak (polling) veya sayfa focus'unda yeniler.

---

## 10. Database

### Tablolar

```text
Users (AspNetUsers + Identity tabloları)
Organizations
OrganizationMembers
Projects
Tasks
Friendships
AccountDeletionRequests   (GDPR onay token'ları)
```

Ekstra modüller için:

```text
UserLogins (Identity – OAuth)
```

### İlişkiler

```text
User 1 ── N OrganizationMember N ── 1 Organization
Organization 1 ── N Project
Project 1 ── N Task
User 1 ── N Task (assigned)
User 1 ── N Task (created)
User N ── N User (Friendship)
```

```text
User
 │
 ├──── OrganizationMember ──── Organization
 │                                  │
 │                               Project
 │                                  │
 ├──── (assignedTo / createdBy) ── Task
 │
 └──── Friendship ──── User
```

Delete davranışları:

| İlişki | OnDelete |
|--------|----------|
| Organization → Project → Task | Cascade |
| Organization → OrganizationMember | Cascade |
| User → OrganizationMember | Cascade |
| User → Task.assignedUserId | SetNull |
| User → Task.createdByUserId | SetNull |
| User → Friendship | Cascade |

Index'ler: `Tasks(projectId)`, `Tasks(assignedUserId)`, `Tasks(status)`, `Tasks(deadline)`, `OrganizationMembers(userId)`.

---

## 11. Advanced Search / Filter / Sort / Pagination

```http
GET /api/tasks?search=backend&status=IN_PROGRESS&priority=HIGH
              &assignedUserId={id}&projectId={id}
              &sortBy=deadline&sortDir=asc&page=1&pageSize=20
```

Response:

```json
{
  "items": [ ... ],
  "page": 1,
  "pageSize": 20,
  "totalCount": 137
}
```

Kurallar:

- Sonuçlar **her zaman** kullanıcının üye olduğu organizasyonlarla sınırlıdır (veri sızıntısı olmaz).
- `search`: title + description içinde `ILIKE` araması.
- `sortBy` whitelist: `deadline`, `priority`, `createdAt`, `updatedAt`, `title`.
- `pageSize` en fazla 100.
- Geçersiz parametreler `400 Bad Request` döner.

---

## 12. Çoklu Dil Desteği

> ⚠️ **Subject gereksinimi:** i18n sistemi, en az 3 **tam** çeviri, UI'da dil seçici, **tüm** kullanıcıya görünen metinler çevrilebilir olmalı.

- Diller: English, Türkçe, Deutsch
- Frontend: `react-i18next`, `locales/en.json`, `tr.json`, `de.json`
- Dil seçimi localStorage'da tutulur.
- **Backend hata mesajları:** Backend metin yerine hata **kodu** döner (örn. `"code": "TASK_NOT_FOUND"`), frontend bu kodu çevirir. Böylece backend tarafında ayrı bir çeviri gerekmez.
- Privacy Policy ve ToS sayfaları da çevrilmelidir.
- Confirmation email'leri kullanıcının dilinde gönderilir (backend'de basit şablonlar).

---

## 13. Custom Design System

> ⚠️ **Subject gereksinimi:** En az **10 reusable component**, renk paleti, tipografi ve ikonlar.

Component'ler:

```text
Button, Input, Card, Modal, Navbar, Sidebar,
Badge, Avatar, Dropdown, Table, Pagination, Toast
```

Ayrıca:

- Color palette (Tailwind config içinde token olarak)
- Typography skalası
- Icon seti (örn. Lucide)
- Spacing kuralları

---

## 14. GDPR

> ⚠️ **Subject gereksinimi:**
> - Kullanıcı verisini talep edebilmeli
> - Onay ile veri silme
> - Okunabilir formatta export
> - **Data işlemleri için confirmation email** (v1'de yoktu)

Settings / Privacy sayfası:

```text
[ Download My Data ]
[ Delete My Account ]
```

### Export

`GET /api/me/export` → JSON dosyası:

```json
{
  "profile": { "name": "...", "email": "...", "createdAt": "..." },
  "friends": [],
  "organizations": [ { "name": "...", "role": "MEMBER" } ],
  "projectsCreated": [],
  "tasksAssigned": [],
  "tasksCreated": []
}
```

Export sonrası kullanıcıya "verileriniz indirildi" bilgilendirme emaili gönderilir.

### Hesap silme akışı

```text
1. Kullanıcı "Delete My Account" der, UI'da şifresini girer
2. POST /api/me/delete-request  → tek kullanımlık, süreli (örn. 1 saat) token'lı email gönderilir
3. Kullanıcı email'deki linke tıklar
4. POST /api/me/delete-confirm { token }  → hesap silinir
5. "Hesabınız silindi" emaili gönderilir
```

Silme politikası:

- Kullanıcının organizasyon üyelikleri ve arkadaşlıkları silinir.
- Atanmış task'larda `assignedUserId = null` olur.
- Oluşturduğu task'larda `createdByUserId = null` olur (UI'da "Deleted user" görünür).
- Kullanıcı bir organizasyonun tek ADMIN'iyse, silmeden önce rolü devretmesi istenir.

### Email altyapısı

- Geliştirme ve demo için Docker Compose'da **Mailpit** (sahte SMTP + web UI, `http://localhost:8025`).
- SMTP ayarları `.env` dosyasından okunur.

---

## 15. Teknolojiler

```text
Frontend
├── React
├── TypeScript
├── Tailwind CSS
└── react-i18next

Backend
├── C# / .NET (güncel LTS)
├── ASP.NET Core Web API
├── ASP.NET Core Identity
├── JWT Authentication (httpOnly cookie)
├── Entity Framework Core + Npgsql
├── FluentValidation
└── Swagger / OpenAPI

Database
└── PostgreSQL

Infra
├── Docker + Docker Compose
├── Nginx (reverse proxy + TLS)
└── Mailpit (SMTP)
```

Akış:

```text
Browser ──HTTPS──▶ Nginx ─┬─▶ React (static)
                          └─▶ /api ─▶ ASP.NET Core ─▶ EF Core ─▶ PostgreSQL
                                           └─▶ SMTP (Mailpit)
```

---

## 16. Backend Detayları

### 16.1 Klasör yapısı

```text
backend/
├── TeamFlow.Api/
│   ├── Controllers/
│   ├── Domain/            Entity'ler + enum'lar
│   ├── Data/              AppDbContext, Configurations/, Migrations/, Seed/
│   ├── Dtos/              Request / Response modelleri
│   ├── Validators/        FluentValidation
│   ├── Services/          İş mantığı
│   ├── Authorization/     Org policy handler'ları
│   ├── Middleware/        LastSeen, exception handling
│   └── Program.cs
├── TeamFlow.Tests/        xUnit + WebApplicationFactory
└── Dockerfile
```

### 16.2 Authentication

```text
Login Request
     ↓
ASP.NET Core Identity (password verify)
     ↓
JWT üretilir
     ↓
httpOnly + Secure + SameSite cookie olarak döner
     ↓
Frontend sonraki isteklerde cookie'yi otomatik gönderir
```

- Token localStorage'da **tutulmaz** (XSS riski).
- Nginx sayesinde frontend ve API aynı origin'de olduğu için CORS gerekmez.
- Login endpoint'ine rate limiting (ASP.NET Core `RateLimiter`).

### 16.3 Validation ve hata formatı

- Her request DTO'su için FluentValidation kuralı.
- Hatalar tutarlı `ProblemDetails` formatında döner:

```json
{
  "status": 400,
  "code": "VALIDATION_ERROR",
  "errors": { "title": ["REQUIRED"] }
}
```

- Tarihler UTC ISO-8601, enum'lar string (`"IN_PROGRESS"`).

### 16.4 Endpoint'ler

```http
# Auth
POST   /api/auth/register
POST   /api/auth/login
POST   /api/auth/logout
GET    /api/auth/me

# Users / Profile
GET    /api/users/{id}
PUT    /api/users/me
POST   /api/users/me/avatar
DELETE /api/users/me/avatar
GET    /api/users/search?q=

# Friends
GET    /api/friends                    (online status dahil)
GET    /api/friends/requests
POST   /api/friends/requests           { userId }
POST   /api/friends/requests/{id}/accept
DELETE /api/friends/{userId}

# Organizations
GET    /api/organizations              (üye olunanlar)
POST   /api/organizations
GET    /api/organizations/{id}
PUT    /api/organizations/{id}
DELETE /api/organizations/{id}

# Members
GET    /api/organizations/{id}/members
POST   /api/organizations/{id}/members         { email, role }
PUT    /api/organizations/{id}/members/{userId} { role }
DELETE /api/organizations/{id}/members/{userId}

# Projects
GET    /api/organizations/{orgId}/projects
POST   /api/organizations/{orgId}/projects
GET    /api/projects/{id}
PUT    /api/projects/{id}
DELETE /api/projects/{id}

# Tasks
GET    /api/tasks?...                  (advanced search)
POST   /api/projects/{projectId}/tasks
GET    /api/tasks/{id}
PUT    /api/tasks/{id}
PATCH  /api/tasks/{id}/status
DELETE /api/tasks/{id}

# Admin (SITE_ADMIN)
GET    /api/admin/users?page=&search=
GET    /api/admin/users/{id}
PUT    /api/admin/users/{id}
PUT    /api/admin/users/{id}/role
DELETE /api/admin/users/{id}

# GDPR
GET    /api/me/export
POST   /api/me/delete-request
POST   /api/me/delete-confirm

# Health
GET    /api/health
```

### 16.5 Test

- Yetki matrisi için integration testleri (her rol × her kritik endpoint).
- Search filtreleri ve veri izolasyonu testleri.
- Concurrency (409) testi.

---

## 17. README Gereksinimleri

> ⚠️ **Subject gereksinimi:** README İngilizce olmalı ve aşağıdaki bölümleri içermeli. Eksik README değerlendirmeyi olumsuz etkiler.

- İlk satır (italik): *This project has been created as part of the 42 curriculum by <login1>, <login2>, ...*
- **Description:** proje adı, amacı, temel özellikler
- **Instructions:** gereksinimler, `.env` kurulumu, adım adım çalıştırma
- **Resources:** referanslar + **AI'ın hangi işlerde ve hangi kısımlarda kullanıldığı**
- **Team Information:** her üyenin rolü ve sorumlulukları
- **Project Management:** iş organizasyonu, araçlar, iletişim kanalları
- **Technical Stack:** teknolojiler ve seçim gerekçeleri (neden PostgreSQL vb.)
- **Database Schema:** diyagram, tablolar, ilişkiler, önemli alanlar ve tipleri
- **Features List:** özellikler + kimin yaptığı
- **Modules:** modül listesi, puan hesabı, gerekçe, nasıl implement edildiği, kimin yaptığı
- **Individual Contributions:** kişi bazlı detaylı katkılar ve karşılaşılan zorluklar

---

## 18. Privacy Policy & Terms of Service

> ⚠️ **Subject gereksinimi:** Eksik veya placeholder sayfalar **projenin reddedilmesine** yol açar.

- `/privacy` ve `/terms` sayfaları, footer'dan link verilir.
- İçerik TeamFlow'a özgü olmalı:
  - Toplanan veriler: ad, email, avatar, organizasyon / proje / task verileri, `lastSeenAt`
  - Kullanım amacı, saklama süresi
  - GDPR hakları: export ve silme (Settings sayfasına link)
  - Cookie kullanımı (auth cookie)
- 3 dilde çevrilmiş olmalı.

---

## 19. Docker

```text
docker-compose.yml
├── nginx      (443 → TLS, / → frontend, /api → backend)
├── frontend   (React build)
├── backend    (ASP.NET Core)
├── postgres   (volume ile kalıcı veri)
└── mailpit    (SMTP + web UI)
```

```bash
cp .env.example .env
docker compose up --build
```

- TLS: self-signed sertifika, container build sırasında veya bir init script ile otomatik üretilir.
- HTTP (80) isteği HTTPS'e (443) yönlendirilir.
- Backend migration'ları başlangıçta otomatik uygulanır, demo seed data yüklenir.
- Postgres ve backend dışarıya port açmaz; sadece nginx (ve geliştirme için mailpit UI) açılır.

`.env.example`:

```env
POSTGRES_DB=teamflow
POSTGRES_USER=teamflow
POSTGRES_PASSWORD=change_me
JWT_SECRET=change_me_at_least_32_chars
JWT_EXPIRES_MINUTES=60
SMTP_HOST=mailpit
SMTP_PORT=1025
SMTP_FROM=no-reply@teamflow.local
SEED_ADMIN_EMAIL=admin@teamflow.local
SEED_ADMIN_PASSWORD=change_me
```

---

## 20. Modüller ve Puanlar

### Ana 14 puan

| Modül | Tip | Puan | Gereksinim karşılanıyor mu? |
|-------|-----|:----:|-----------------------------|
| Framework (frontend + backend) | Major | 2 | React + ASP.NET Core |
| Standard User Management | Major | 2 | Profil, avatar (default dahil), friends, **online status** |
| Advanced Permissions | Major | 2 | **User CRUD (admin panel)**, global + org rolleri, role göre farklı view'lar |
| Organization System | Major | 2 | Org CRUD, üye ekle/çıkar, org içi işlemler |
| ORM | Minor | 1 | EF Core |
| Multiple Languages | Minor | 1 | EN / TR / DE, dil seçici, tüm metinler |
| Additional Browsers | Minor | 1 | Firefox + Safari (veya Edge); test edilir, kısıtlar belgelenir |
| Advanced Search | Minor | 1 | Filtre, sıralama, pagination |
| Custom Design System | Minor | 1 | 12 component, palet, tipografi, ikon |
| GDPR | Minor | 1 | Export, onaylı silme, **confirmation email** |
| **Toplam** | | **14** | |

### Yedek / bonus

| Modül | Tip | Puan | Not |
|-------|-----|:----:|-----|
| OAuth 2.0 (GitHub veya 42) | Minor | 1 | Identity external login |
| Data Import / Export | Minor | 1 | JSON / CSV / XML, validasyonlu import, bulk işlem |
| **Toplam** | | **16** | |

Gerekirse eklenebilecek diğer düşük maliyetli modüller:

- **Notification system (Minor):** Tüm create / update / delete işlemleri için bildirim (in-app, polling ile).
- **User activity analytics dashboard (Minor)**

> Not: Bonus en fazla 5 puan sayılır. Sadece **tamamen çalışan** modüller puan alır; yarım modül = 0 puan.

---

## 21. Yol Haritası

| Faz | İçerik | Backend | Frontend / DevOps |
|-----|--------|---------|-------------------|
| 0 | Altyapı | Proje iskeleti, EF + Postgres, Swagger, `/api/health` | Compose, nginx + TLS, React iskeleti, design system temeli |
| 1 | Auth + User | Identity, JWT cookie, profil, avatar, friends, online status | Login/Register, Profile, Friends sayfaları |
| 2 | Organization | Org CRUD, üyeler, roller | Organization sayfaları |
| 3 | Permissions | Org policy handler'ları, SITE_ADMIN, admin user CRUD | Rol bazlı UI, Admin paneli |
| 4 | Project + Task | CRUD, iş kuralları, concurrency | Project/Task sayfaları, board/liste |
| 5 | Search | Filtre, sıralama, pagination | Arama/filtre UI |
| 6 | GDPR | Export, onaylı silme, email | Settings/Privacy sayfası |
| 7 | Zorunlu sayfalar + i18n | Hata kodları | Privacy/ToS, 3 dil |
| 8 | Ekstra modüller | OAuth, import/export | İlgili UI |
| 9 | Cilalama | Seed data, testler | Browser testleri, console temizliği, README |

İlk gün yapılacaklar:

1. Takım rollerinin belirlenmesi
2. API contract'ı (OpenAPI) üzerinde anlaşma: endpoint'ler, DTO'lar, hata formatı, enum'lar
3. Frontend mock data ile başlar, backend paralel ilerler

---

## 22. AI Kullanımı

Subject kuralları:

- Sadece **tamamen anladığın** AI çıktısını kullan.
- Evaluation'da her üye projeyi ve kendi katkısını açıklayabilmeli.
- Evaluation sırasında **canlı küçük değişiklik** istenebilir.
- README'nin Resources bölümünde AI'ın nerede ve nasıl kullanıldığı belirtilmeli.

Pratik kural: Kritik parçaları (auth, permissions, DB şeması) kendin yaz; AI'ı açıklama, review ve tekrarlayan işler için kullan.

---

## 23. Projenin Kısa Tanımı

> **TeamFlow**, kullanıcıların organizasyonlar oluşturabildiği, projeler açabildiği, görevleri ekip üyelerine atayabildiği ve görevlerin durumunu takip edebildiği, role-based bir proje ve görev yönetim platformudur. Uygulama HTTPS üzerinden çalışır, 3 dili destekler ve GDPR haklarını (veri indirme, onaylı hesap silme) sağlar.

Kapsam dışı: AI, Blockchain, oyun, WebSocket, microservices, ELK.
