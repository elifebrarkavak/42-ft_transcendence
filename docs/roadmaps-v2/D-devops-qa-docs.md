# Roadmap D – DevOps, GDPR UI, Testler, Dokümantasyon (v2)

**Kişi:** TBD
**Alan:** `docker-compose.yml`, tüm Dockerfile'lar, `nginx/`, `.env.example`, `.github/workflows/`, `e2e/` (Playwright), Settings / GDPR / Privacy / Terms sayfaları, `README.md`
**Takım rolü:** Project Manager (board, toplantılar, blocker takibi)
**Modüller:** Additional Browsers, GDPR (A ile – UI + mail akışı)
**Tahmini yük:** ~25%

> v2'de D'ye eklenenler: backend Dockerfile + healthcheck, seed içeriği, şema diyagramı, Playwright API testleri (yetki matrisi, 409, izolasyon), Settings / GDPR UI, Privacy / ToS sayfaları. Zorunlu maddelerin çoğu bu roadmap'te.

---

## Faz 0 – Altyapı (Hafta 1)

- [ ] `docker-compose.yml`: **nginx**, **frontend**, **backend**, **postgres** (volume), **mailpit**
- [ ] nginx: self-signed TLS (container başlarken otomatik), 80 → 443, `/` → frontend (SPA fallback), `/api` → backend
- [ ] Postgres ve backend dışarı port açmaz; sadece nginx (80/443) ve mailpit UI (8025)
- [ ] Backend Dockerfile (multi-stage: `dotnet publish` → `aspnet` runtime)
- [ ] Frontend Dockerfile (multi-stage: `npm ci && npm run build` → statik dosyalar)
- [ ] `.env.example` (POSTGRES_*, JWT_*, SMTP_*, SEED_ADMIN_*); `.env` git-ignored kontrolü
- [ ] GitHub Projects board'u, label'lar, issue şablonu

**Bitti tanımı:** `cp .env.example .env && docker compose up --build` ile `https://localhost` açılıyor.

## Faz 1 – CI + seed içeriği (Hafta 2–3)

- [ ] Healthcheck'ler (`/api/health`, `pg_isready`), `depends_on: condition: service_healthy`
- [ ] GitHub Actions: frontend lint + build, backend build + test
- [ ] Demo seed içeriği (JSON veya tablo): 4–5 kullanıcı (her rol), 2 org, birkaç proje, farklı status / priority / deadline'lı task'lar → A'ya teslim
- [ ] Temiz makinede tek komutla çalıştığını doğrula

## Faz 2 – Privacy Policy + Terms of Service (Hafta 3–4)

- [ ] Privacy Policy metni (TeamFlow'a özgü): toplanan veriler (ad, email, avatar, org / proje / task, `lastSeenAt`), amaç, saklama süresi, GDPR hakları (Settings'e link), cookie kullanımı
- [ ] Terms of Service metni: hesap kuralları, kabul edilebilir kullanım, sorumluluk sınırları, hesap kapatma
- [ ] Metinler EN / TR / DE (`locales/`'a anahtar olarak)
- [ ] `/privacy` ve `/terms` sayfaları (C'nin component'leriyle), footer linkleri

**Bitti tanımı:** İki sayfa 3 dilde, gerçek içerikle, footer'dan erişilebilir.

## Faz 3 – Playwright kurulumu + yetki testleri (Hafta 4–5)

- [ ] `e2e/` klasörü, Playwright config (Chromium + Firefox + WebKit)
- [ ] API testleri (Playwright `request`): yetki matrisi, her rol (SITE_ADMIN, ADMIN, MANAGER, MEMBER) × kritik endpoint (plan Bölüm 6.2)
- [ ] Testler CI'da çalışır (compose ile)
- [ ] Bulunan bug'lar GitHub Issues'a, A'ya atanır

## Faz 4 – 409 + veri izolasyonu testleri (Hafta 5–6)

- [ ] Concurrency testi: aynı task'a iki paralel güncelleme → biri 409
- [ ] Veri izolasyonu: başka org'un task / project'i search'te ve detayda asla dönmez
- [ ] UI smoke testi: register → login → org → proje → task → status değiştir

## Faz 5 – Browser testleri (Hafta 6–7)

- [ ] Manuel test checklist'i: her sayfa × her rol
- [ ] Tüm akışlar Firefox ve Safari/Edge'de test (Playwright + manuel)
- [ ] Farklar düzeltilir (sahibiyle) veya belgelenir
- [ ] `docs/browser-compatibility.md`: sürümler, sonuçlar, bilinen kısıtlar

**Bitti tanımı:** Additional Browsers modülü için tam uyumluluk + belgelenmiş kısıtlar.

## Faz 6 – Settings / GDPR UI + mail akışı (Hafta 7–8)

- [ ] Settings / Privacy sayfası: **Download My Data** (JSON indirme), **Delete My Account** (parola soran onay modalı)
- [ ] Email linkinin açtığı silme onay sayfası (`token` ile `POST /api/me/delete-confirm`)
- [ ] Tek ADMIN olduğu için silme engellenince açıklayıcı mesaj
- [ ] Mailpit ayarları (A ile), uçtan uca test: export emaili, silme linki, "hesabınız silindi", 3 dil

**Bitti tanımı:** GDPR akışı Mailpit'teki linkle uçtan uca çalışıyor.

## Faz 7 – Console temizliği (Hafta 8)

- [ ] Her sayfa × her rol × 3 dil: Chrome console'da **sıfır warning / error**
- [ ] Mixed content, favicon 404, source map, React dev uyarıları
- [ ] Bulunanları sahiplerine issue olarak aç

## Faz 8 – Bonus havuzu (Hafta 9)

- [ ] Data Import / Export UI: dosya yükleme (JSON / CSV), validasyon hataları, export indirme, bulk işlem (A'nın endpoint'leri hazırsa)

## Faz 9 – README + final kontrol (Hafta 10)

- [ ] Database Schema diyagramı (Mermaid ER veya görsel) → A kontrol eder
- [ ] `README.md` (İngilizce), subject'in tüm bölümleri:
  - İlk satır (italik): *This project has been created as part of the 42 curriculum by <login1>, <login2>, <login3>, <login4>*
  - Description, Instructions (gereksinimler, `.env`, adım adım çalıştırma)
  - Resources + **AI kullanımı** (her üyeden topla)
  - Team Information, Project Management
  - Technical Stack + gerekçeler
  - Database Schema
  - Features List (kim yaptı), Modules (puan, gerekçe, kim yaptı)
  - Individual Contributions (her üye kendi kısmını yazar)
- [ ] Final kontrol (plan Bölüm 3): tek komut, HTTPS, console, Privacy/ToS, `.env`, herkesin commit'i, README
- [ ] Temiz klonla son deneme: `git clone` → `cp .env.example .env` → `docker compose up --build`

---

## Project Manager görevleri (sürekli)

- [ ] Haftalık sync'i yönet, kısa not tut (karar, blocker, sonraki hafta)
- [ ] Board'u güncel tut; backend darboğazını erken fark et
- [ ] Faz sonlarında ortak takvime göre durum kontrolü
- [ ] Herkesin düzenli commit attığını takip et
- [ ] Bonus havuzuna geçme kararı (C ile)

## Bağımlılıklar

| Ne | Kimden / Kime | Ne zaman |
|----|---------------|----------|
| Çalışan compose + nginx + TLS | → herkes | Hafta 1 sonu |
| Env değişken isimleri | ← A | Hafta 1 |
| Seed içeriği | → A | Hafta 3 |
| Temel component'ler, i18n | ← C | Hafta 2–3 |
| Yetki / 409 / izolasyon test sonuçları | → A | Faz 3–4 |
| GDPR endpoint'leri | ← A | Faz 6 |
| Import / Export API | ← A | Hafta 9 |

## Evaluation savunma notları

- Container mimarisi, neden backend / postgres dışarı açık değil
- TLS sertifikası nasıl üretiliyor, HTTP → HTTPS
- Secret yönetimi (`.env`, `.env.example`)
- Yetki matrisi ve concurrency nasıl test edildi
- Browser uyumluluğu, bilinen kısıtlar
- GDPR akışı (UI + email)
- Takım organizasyonu (PM)
