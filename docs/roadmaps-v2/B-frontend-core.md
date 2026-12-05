# Roadmap B – Frontend 1: Uygulama Akışı (v2)

**Kişi:** TBD
**Alan:** `frontend/` iskeleti, routing, API katmanı (`frontend/src/api/`), iş sayfaları (auth, org, project, task, search)
**Takım rolü:** Developer
**Modüller:** Framework (A ile), Advanced Permissions (A, C ile – rol bazlı UI), Organization System (A ile), Advanced Search (A ile)
**Tahmini yük:** ~25%

> v2'de B'den alınan: admin paneli (C'ye geçti). UI component'leri C'den kullanılır; tüm metinler `t('...')` ile.

---

## Faz 0 – Altyapı (Hafta 1)

- [ ] Vite + React + TypeScript + Tailwind projesi (`frontend/`)
- [ ] ESLint + Prettier, `tsc` strict
- [ ] React Router: public / protected route ayrımı, 404 sayfası
- [ ] Layout iskeleti: Navbar + Sidebar + içerik + Footer (Privacy / Terms linkleri)
- [ ] API client:
  - `fetch` + `credentials: 'include'`
  - Hata cevabı `{ status, code, errors }` olarak parse
  - 401 → login, 409 → "kayıt değişti, yenile" toast'u
- [ ] `api-contract.md`'ye göre TypeScript tipleri
- [ ] Mock data katmanı (backend hazır olana kadar)

**Bitti tanımı:** `npm run build` hatasız, boş sayfalar arasında gezilebiliyor, console temiz.

## Faz 1 – Auth (Hafta 2–3)

- [ ] Login ve Register sayfaları (validasyon backend kurallarıyla aynı)
- [ ] Auth context: `GET /api/auth/me`, logout
- [ ] Protected route
- [ ] Form alanı bazında backend hata kodlarını gösterme

**Bitti tanımı:** Gerçek backend'le kayıt / giriş / çıkış, yenilemede oturum korunuyor.

## Faz 2 – Organization (Hafta 3–4)

- [ ] Organizasyon listesi + oluşturma modalı
- [ ] Organizasyon detay: düzenleme, silme (onay modalı)
- [ ] Üyeler sekmesi: email ile ekleme, rol değiştirme, çıkarma
- [ ] Son ADMIN kuralı hatasını anlaşılır gösterme

## Faz 3 – Rol bazlı UI (Hafta 4–5)

- [ ] Yetki yardımcıları: `canEditOrg`, `canManageProjects`, `canDeleteTask` vb. (plan Bölüm 6.2) → C de admin panelinde kullanır
- [ ] MEMBER silme / düzenleme butonlarını görmez; MANAGER proje oluşturur ama silemez
- [ ] SITE_ADMIN için Navbar'da "Admin Panel" linki (sayfa C'de)
- [ ] Yetkisiz route'a girişte yönlendirme

**Bitti tanımı:** Her rol farklı buton / menü seti görüyor.

## Faz 4 – Project + Task (Hafta 5–6)

- [ ] Org içinde proje listesi + oluşturma / düzenleme / silme
- [ ] Task **board** (TODO / IN_PROGRESS / DONE) ve **liste** görünümü
- [ ] Task modalı: title, description, priority, deadline, assignee (org üyeleri)
- [ ] MEMBER için sadece kendi task'ının status değişimi (`PATCH /api/tasks/{id}/status`)
- [ ] 409 yönetimi: toast + yeniden çek
- [ ] Polling (örn. 30 sn) ve pencere focus'unda yeniden çekme

## Faz 5 – Search (Hafta 6–7)

- [ ] "Tasks" sayfası: search (debounce), status / priority / assignee / project filtreleri
- [ ] Sıralama ve sayfalama (C'nin Pagination component'i)
- [ ] Filtre durumu URL query string'de
- [ ] Boş sonuç ve yükleniyor durumları

## Faz 6–7 – Stabilizasyon + i18n (Hafta 7–8)

- [ ] Kendi sayfalarında bug fix (D'nin test sonuçlarına göre)
- [ ] Eksik çeviri anahtarı kalmadığını kontrol et (3 dil)

## Faz 8 – Bonus havuzu (Hafta 9)

- [ ] OAuth login butonu ve callback sonrası yönlendirme (A'nın backend'i hazırsa)

## Faz 9 – Cilalama (Hafta 10)

- [ ] Kendi sayfalarında console warning / error taraması
- [ ] README: Features List (B) ve Individual Contributions (B)

---

## Bağımlılıklar

| Ne | Kimden / Kime | Ne zaman |
|----|---------------|----------|
| API contract | ← A | Hafta 1 sonu |
| Temel component'ler | ← C | Hafta 2 sonu |
| Table, Pagination, Dropdown, Badge | ← C | Hafta 4 |
| i18n altyapısı | ← C | Hafta 3 |
| Yetki yardımcıları | → C (admin paneli) | Hafta 4 |
| Frontend Dockerfile, SPA fallback | ↔ D | Hafta 1–2 |

## Evaluation savunma notları

- Cookie tabanlı auth'ta frontend neden token görmüyor
- Rol bazlı UI sadece görünüm; asıl güvenlik backend'de
- 409 akışı ve veri yenileme
- Search state'inin URL'de tutulması
