# TeamFlow – Takım Roadmap'leri (v2, dengeli yük)

v1 (`../roadmaps/`) yükü dengesizdi: backend ~40%, DevOps ~15%. v2'de **backend yine tek kişide**, ama backend dışı işler (Dockerfile, seed içeriği, şema diyagramı, testlerin büyük kısmı, bonuslar) diğerlerine dağıtıldı.

Ana kaynak: `teamflow_project_plan_v2.md` ve [`../api-contract.md`](../api-contract.md).

## Kişiler, roller, yük

| Kişi | Alan | Takım rolü | Tahmini yük | Roadmap |
|------|------|-----------|:-----------:|---------|
| A – Samet | Backend (sadece API + DB) | Tech Lead / Architect | ~25% | [A-backend.md](A-backend.md) |
| B – TBD | Frontend: uygulama akışı (auth, org, project, task, search) | Developer | ~25% | [B-frontend-core.md](B-frontend-core.md) |
| C – TBD | Frontend: design system, i18n, profil / friends, admin paneli | Product Owner | ~25% | [C-frontend-ui-i18n.md](C-frontend-ui-i18n.md) |
| D – TBD | DevOps, GDPR + yasal sayfalar UI, testler, dokümantasyon | Project Manager | ~25% | [D-devops-qa-docs.md](D-devops-qa-docs.md) |

> Yük tahmini zorluk ve süreye göre. A'nın görev sayısı az ama görevleri en zor ve en kritik olanlar; bu yüzden listesi kasıtlı olarak daha kısa.

## v1 → v2 ne değişti

| İş | v1 | v2 |
|----|----|----|
| Backend Dockerfile, healthcheck | A + D | **D** |
| Demo seed data içeriği (hangi kullanıcı / org / task) | A | **D** yazar (JSON / tablo), A koda döker |
| Database Schema diyagramı (README) | A | **D** çizer, A kontrol eder |
| Yetki matrisi, veri izolasyonu, 409 testleri | A (xUnit) | **D** (Playwright API testleri); A sadece birkaç kritik xUnit testi |
| Settings / GDPR UI, silme onay sayfası | C | **D** |
| Privacy / ToS sayfa bileşenleri | C | **D** (metinler zaten D'de) |
| Admin paneli UI | B | **C** |
| Bonus modüller (OAuth, Import/Export) | A'nın roadmap'inde | **Ortak havuz**, ana 14 puan bitince |

## Modül sahipliği

| Modül | Tip | Puan | Sahip |
|-------|-----|:----:|-------|
| Framework (React + ASP.NET Core) | Major | 2 | A + B |
| Standard User Management | Major | 2 | A (API) + C (UI) |
| Advanced Permissions | Major | 2 | A (API) + B (rol bazlı UI) + C (admin paneli) |
| Organization System | Major | 2 | A + B |
| ORM (EF Core) | Minor | 1 | A |
| Multiple Languages | Minor | 1 | C |
| Additional Browsers | Minor | 1 | D |
| Advanced Search | Minor | 1 | A + B |
| Custom Design System | Minor | 1 | C |
| GDPR | Minor | 1 | A (API) + D (UI + mail) |
| **Toplam** | | **14** | |

### Bonus havuzu (sadece ana 14 puan tamamen çalışınca)

| Modül | Puan | Önerilen dağılım |
|-------|:----:|------------------|
| OAuth 2.0 (GitHub veya 42) | 1 | A (backend) + B (buton, callback) |
| Data Import / Export | 1 | A (endpoint'ler) + D (UI) |

> Yarım modül = 0 puan. Bonusa geçme kararını PO (C) ve PM (D) birlikte verir.

## Ortak takvim

| Faz | Hafta | A – Backend | B – Frontend core | C – UI + i18n | D – DevOps/GDPR/QA |
|-----|:-----:|-------------|-------------------|---------------|--------------------|
| 0 Altyapı | 1 | API contract, iskelet, health | React iskeleti, router, API client | Tailwind token'ları, ilk component'ler | Compose, nginx + TLS, mailpit, Dockerfile'lar |
| 1 Auth + User | 2–3 | JWT cookie, profil, avatar, friends, online | Login / Register, protected route | Modal / Toast / Avatar, Profile, Friends | CI, healthcheck'ler, seed içeriği |
| 2 Organization | 3–4 | Org CRUD, üyeler, roller | Org sayfaları, üye yönetimi | i18n altyapısı, dil seçici | Privacy / ToS metinleri + sayfaları |
| 3 Permissions | 4–5 | Policy handler'lar, SITE_ADMIN, admin CRUD | Rol bazlı UI | 12 component tamam, admin paneli | Playwright kurulumu, yetki matrisi testleri |
| 4 Project + Task | 5–6 | CRUD, iş kuralları, 409 | Project / Task sayfaları, board | Hata kodu çevirileri, admin paneli bitiş | 409 + veri izolasyonu testleri |
| 5 Search | 6–7 | Filtre, sıralama, pagination | Search / filter UI | Responsive + a11y turu | Browser testleri (Firefox, Safari/Edge) |
| 6 GDPR | 7–8 | Export, onaylı silme, email | Kendi sayfalarında bug fix | Email şablon metinleri (3 dil) | Settings / GDPR UI, mail akışı testi |
| 7 i18n + zorunlular | 8 | Hata kodları tamam | Eksik çeviri anahtarları | 3 dil tam | Console temizliği |
| 8 Bonus | 9 | OAuth / import-export API | OAuth butonu | Görsel tutarlılık | Import / export UI |
| 9 Cilalama | 10 | Kritik xUnit testleri, seed kodu | Bug fix | Bug fix | README, şema diyagramı, final kontrol |

## Bağımlılıklar

- **1. hafta sonu:** A `docs/api-contract.md` dosyasını kilitler (DTO'lar, enum'lar, hata kodları). B, C, D bu sözleşmeye göre mock data / test yazar.
- **1. hafta sonu:** D `docker compose up --build` ile nginx + postgres + mailpit + backend ayağa kalkacak hale getirir.
- **2. hafta sonu:** C temel component'leri (Button, Input, Card, Modal, Toast) teslim eder. B ve D sayfalarını bunlarla kurar.
- **3. hafta:** C i18n altyapısını teslim eder; o andan sonra kimse hard-coded metin yazmaz.
- Contract değişikliği: önce `api-contract.md` PR'ı, sonra kod. A onaylar.

## Çalışma kuralları

- **Board:** GitHub Projects (D yönetir). Her task bir issue.
- **Branch:** `feat/<alan>-<konu>`, `fix/...`, `docs/...`. `main`'e direkt push yok.
- **PR:** Küçük tutulur, en az 1 kişi review eder. Backend PR'larını tercihen D review eder (testleri o yazıyor).
- **Commit:** `feat:`, `fix:`, `refactor:`, `docs:`, `test:`, `chore:`. Herkes kendi işini kendi commit'ler.
- **Toplantı:** Haftalık sync (D) + gerektiğinde kısa blocker görüşmesi.
- **Bitti tanımı (genel):** Review'dan geçti, `main`'e merge edildi, Chrome console'da hata yok, metinler 3 dilde, contract / README güncel.

## Evaluation için herkes

- Kendi alanını ve **en az bir paragrafla** diğerlerinin alanını anlatabilmeli.
- Kendi kodunda canlı küçük değişiklik yapabilmeli.
- AI'ı nerede kullandığını README'nin Resources bölümüne yazmalı.
