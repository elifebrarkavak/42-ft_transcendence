# Roadmap C – Frontend 2: Design System, i18n, Kullanıcı Sayfaları, Admin Paneli (v2)

**Kişi:** TBD
**Alan:** `frontend/src/components/ui/`, `frontend/src/locales/`, `tailwind.config`, Profile, Friends ve Admin sayfaları
**Takım rolü:** Product Owner (backlog önceliklendirme, tamamlanan işin onayı)
**Modüller:** Custom Design System, Multiple Languages, Standard User Management (A ile – UI), Advanced Permissions (A, B ile – admin paneli)
**Tahmini yük:** ~25%

> v2'de C'den alınan: Settings / GDPR UI ve Privacy / ToS sayfaları (D'ye geçti). Eklenen: admin paneli (B'den), email şablon metinleri.

---

## Faz 0 – Design system temeli (Hafta 1)

- [ ] Tailwind token'ları: renk paleti (primary, neutral, success, warning, danger), typography, spacing, radius, shadow
- [ ] Icon seti: Lucide (`lucide-react`)
- [ ] `frontend/src/components/ui/` düzeni ve isimlendirme kuralları
- [ ] İlk component'ler: **Button**, **Input**, **Card**

## Faz 1 – Component'ler + Profil / Friends (Hafta 2–3)

- [ ] **Modal**, **Toast** (hafta 2 sonu → B ve D'ye teslim)
- [ ] **Avatar** (default avatar, online noktası), **Badge** (status / priority / rol varyantları)
- [ ] Profil sayfası: görüntüleme, düzenleme (validasyon), avatar upload (tip / boyut kontrolü)
- [ ] Friends sayfası: liste + online göstergesi, gelen istekler, kullanıcı arama + istek gönderme
- [ ] Friends listesini periyodik yenileme (30 sn)

**Bitti tanımı:** Profil + avatar + arkadaşlar + online durumu gerçek backend'le çalışıyor.

## Faz 2 – i18n altyapısı (Hafta 3–4)

- [ ] `react-i18next`, `locales/en.json`, `tr.json`, `de.json`
- [ ] Anahtar isimlendirme kuralı (`tasks.form.title`, `errors.TASK_NOT_FOUND`)
- [ ] Dil seçici (Navbar), localStorage
- [ ] Ekibe kısa not: yeni metin = yeni anahtar, 3 dosyaya birden

## Faz 3 – Component'ler tamam + Admin paneli (Hafta 4–5)

- [ ] **Navbar**, **Sidebar**, **Dropdown**, **Table**, **Pagination**
- [ ] 12 component tamam: Button, Input, Card, Modal, Navbar, Sidebar, Badge, Avatar, Dropdown, Table, Pagination, Toast
- [ ] Design system vitrin sayfası (`/design-system`, sadece dev) veya README'de component listesi
- [ ] Admin paneli (`/admin`, SITE_ADMIN): kullanıcı listesi (arama + sayfalama, Table + Pagination)

## Faz 4 – Admin paneli bitiş + hata çevirileri (Hafta 5–6)

- [ ] Admin: kullanıcı detay, düzenleme, silme (onay modalı), site rolü verme
- [ ] SITE_ADMIN olmayanların `/admin`'e erişimi engellenir (B'nin yetki yardımcılarıyla)
- [ ] A'nın hata kodu listesinden `errors.*` çevirileri (EN / TR / DE)
- [ ] Validasyon kodları (`REQUIRED`, `TOO_LONG` ...) için ortak çeviri

**Bitti tanımı:** SITE_ADMIN kullanıcıları görüntüleyip düzenleyip silebiliyor; diğer roller paneli göremiyor.

## Faz 5 – Responsive + erişilebilirlik (Hafta 6–7)

- [ ] Mobil / tablet / desktop kırılımları; Sidebar mobilde açılır menü
- [ ] Klavye navigasyonu, focus görünürlüğü, Modal'da focus trap + `Esc`
- [ ] `aria-*`, form label'ları, kontrast (WCAG AA)
- [ ] Lighthouse accessibility kontrolü (tüm sayfalar, B ve D'nin sayfaları dahil)

## Faz 6 – Email şablon metinleri (Hafta 7–8)

- [ ] GDPR emaillerinin metinleri EN / TR / DE: export bilgilendirme, silme onay linki, "hesabınız silindi" → A'ya teslim

## Faz 7 – 3 dil tam (Hafta 8)

- [ ] Tüm uygulamada çevrilmemiş metin taraması (3 dilde her sayfa)
- [ ] Tarih / sayı formatları dile göre

## Faz 8–9 – Cilalama (Hafta 9–10)

- [ ] Görsel tutarlılık turu (boşluk, renk, ikon)
- [ ] README: Custom Design System, Multiple Languages modül açıklamaları, Individual Contributions (C)

---

## Product Owner görevleri (sürekli)

- [ ] Backlog'u GitHub Projects'te önceliklendir (D ile)
- [ ] Her faz sonunda tamamlanan işleri plana göre kontrol et ve onayla
- [ ] Modül gereksinimlerinin (subject) karşılandığını takip et
- [ ] Bonus havuzuna geçme kararı (D ile)

## Bağımlılıklar

| Ne | Kimden / Kime | Ne zaman |
|----|---------------|----------|
| Temel component'ler | → B, D | Hafta 2 sonu |
| Kalan component'ler | → B, D | Hafta 4 |
| i18n altyapısı | → herkes | Hafta 3 |
| Yetki yardımcıları | ← B | Hafta 4 |
| Admin endpoint'leri | ← A | Faz 3 |
| Hata kodu listesi | ← A | Her faz |
| Email şablon metinleri | → A | Hafta 7 |

## Evaluation savunma notları

- Token yapısı ve component API'leri
- i18n: backend neden kod döner, frontend nasıl çevirir
- Erişilebilirlik için yapılanlar
- Admin paneli ve rol bazlı erişim
