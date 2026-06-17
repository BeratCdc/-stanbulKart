# 🚇 İstanbulkart Yönetim Sistemi

İstanbul'un toplu ulaşım kart ekosistemini (Belbim/İstanbulkart) simüle eden full-stack bir web uygulamasıdır. Kart yönetimi, bakiye işlemleri, abonelik paketleri, turnike geçiş simülasyonu, kullanıcı hesapları, kampanyalar ve admin dashboard gibi kapsamlı özellikleri içerir.

> **Not:** Bu proje kişisel gelişim amacıyla oluşturulmuş bir portfolyo projesidir. Gerçek bir ödeme altyapısı içermez, sandbox ortamında çalışır.

---

## 📋 İçindekiler

- [Özellikler](#-özellikler)
- [Mimari](#-mimari)
- [Teknolojiler](#-teknolojiler)
- [Kurulum](#-kurulum)
- [Docker ile Çalıştırma](#-docker-ile-çalıştırma)
- [API Endpoints](#-api-endpoints)
- [Veritabanı Şeması](#-veritabanı-şeması)
- [Testler](#-testler)
- [Ekran Görüntüleri](#-ekran-görüntüleri)

---

## ✨ Özellikler

### Kullanıcı Tarafı
- 🔐 **Kimlik Doğrulama** — Kayıt, Giriş, Şifre Sıfırlama (E-posta ile token tabanlı)
- 💳 **Kart Yönetimi** — Kart başvurusu, birden fazla kart, otomatik bakiye yükleme
- 💰 **Bakiye İşlemleri** — Yükleme, transfer, cashback sistemi
- 🎫 **Abonelik Paketleri** — Kart tipine göre abonelik satın alma ve kullanım
- 🚇 **Turnike Simülatörü** — QR kod ile turnike geçiş simülasyonu
- 🎯 **Kampanyalar** — Yükleme kampanyaları ve cashback ödülleri
- 🔔 **Bildirimler** — SignalR ile gerçek zamanlı bildirimler
- 💳 **Kredi Kartı Yönetimi** — AES şifreli güvenli kart saklama
- 📊 **İşlem Geçmişi** — Tüm işlemlerin detaylı takibi

### Admin Tarafı
- 📈 **Dashboard** — İstatistikler ve genel bakış
- ✅ **Kart Başvuru Yönetimi** — Onay/red, kargo takibi
- 💵 **Bakiye Yönetimi** — Kullanıcı kartlarına bakiye ekleme/çıkarma
- 🔄 **Transfer Onay** — Kullanıcı arası transferleri onaylama/reddetme
- 🎯 **Kampanya Yönetimi** — Kampanya CRUD işlemleri
- 👥 **Rol ve Menü Yönetimi** — Dinamik RBAC sistemi
- 📋 **İşlem Raporları** — Tüm işlemlerin görüntülenmesi

### Arka Plan İşlemleri (Hangfire)
- ♻️ Silinmiş kartların otomatik temizlenmesi
- 💰 Otomatik bakiye yükleme (bakiye < 15 ₺ ise 50 ₺ yükleme)
- 📅 Süresi dolmuş aboneliklerin otomatik deaktivasyonu
- 📦 Kargo süreç simülasyonu + SignalR bildirimleri

---

## 🏗 Mimari

Proje **N-Tier (Katmanlı) Mimari** ile geliştirilmiştir:

```
┌─────────────────────────────────────────────────┐
│           PresentationLayer (MVC)               │
│     ASP.NET Core MVC + Razor Views + SignalR    │
├─────────────────────────────────────────────────┤
│              WebApi Layer                        │
│     ASP.NET Core Web API + JWT Auth + Swagger   │
├─────────────────────────────────────────────────┤
│            BusinessLayer                         │
│  Services/Managers + Validation + AutoMapper    │
├─────────────────────────────────────────────────┤
│          DataAccessLayer                         │
│    Dapper + Repository Pattern + SQLite          │
├─────────────────────────────────────────────────┤
│           EntityLayer                            │
│        Entities + DTOs + Enums                   │
└─────────────────────────────────────────────────┘
```

### Kullanılan Tasarım Desenleri
- **Repository Pattern** — Generic DAL + Entity-specific repositories
- **Service/Manager Pattern** — İş mantığı katmanı
- **DTO Pattern** — Katmanlar arası veri transferi
- **Dependency Injection** — Tüm servislerde DI kullanımı
- **Unit of Work** — Transaction yönetimi
- **Soft Delete** — `IsActive` / `IsDeleted` flag'leri ile kayıt yönetimi
- **ViewComponent Pattern** — Sidebar, CashbackBalance, UserNotifications

---

## 🛠 Teknolojiler

| Kategori | Teknoloji |
|----------|-----------|
| **Framework** | .NET 8.0, ASP.NET Core MVC, ASP.NET Core Web API |
| **Veritabanı** | SQLite |
| **ORM / Data Access** | Dapper, Dapper.Contrib, EF Core (sadece migration) |
| **Kimlik Doğrulama** | Cookie Auth (MVC), JWT Bearer (API), BCrypt.Net |
| **Validation** | FluentValidation |
| **Mapping** | AutoMapper |
| **Ödeme** | Iyzipay (Sandbox) |
| **Gerçek Zamanlı** | SignalR |
| **Arka Plan İşleri** | Hangfire (In-Memory Storage) |
| **E-posta** | MailKit / MimeKit (Mailtrap Sandbox) |
| **QR Kod** | QRCoder |
| **Excel** | ClosedXML |
| **Loglama** | log4net |
| **Şifreleme** | AES-256 (Kart numarası), BCrypt (Şifre) |
| **Test** | xUnit, Moq, Coverlet |
| **Konteyner** | Docker, Docker Compose |
| **UI Teması** | Sneat 1.0.0 (Bootstrap Admin Template) |
| **API Dokümantasyon** | Swagger / OpenAPI |

---

## 🚀 Kurulum

### Gereksinimler
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://www.docker.com/) (opsiyonel)

### Adım Adım Kurulum

**1. Repoyu klonlayın:**
```bash
git clone https://github.com/BeratCdc/Istanbulkart.git
cd Istanbulkart
```

**2. Yapılandırma dosyalarını düzenleyin:**

`PresentationLayer/appsettings.json` ve `WebApi/appsettings.json` dosyalarında connection string'i kendi ortamınıza göre ayarlayın:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=Istanbulkart.db"
  }
}
```

**3. Projeyi çalıştırın:**
```bash
dotnet run --project PresentationLayer
```

**4. Tarayıcıda açın:**
```
http://localhost:5093
```

---

## 🐳 Docker ile Çalıştırma

```bash
docker-compose up --build
```

| Servis | Port | Açıklama |
|--------|------|----------|
| Web Arayüzü (MVC) | `http://localhost:5000` | Kullanıcı ve Admin paneli |
| Web API | `http://localhost:5001` | REST API + Swagger UI |

---

## 🔌 API Endpoints

### Auth Controller
| Method | Endpoint | Auth | Açıklama |
|--------|----------|------|----------|
| `POST` | `/api/Auth/login` | ❌ | JWT token al (turnike cihazı girişi) |

### Turnike Controller
| Method | Endpoint | Auth | Açıklama |
|--------|----------|------|----------|
| `POST` | `/api/Turnike/gecis` | 🔒 JWT | Turnike geçiş işlemi |

**Turnike Geçiş Mantığı:**
- Aktif abonelik varsa → Kalan hak düşürülür (bakiye etkilenmez)
- Abonelik yoksa → Bakiyeden 15 ₺ düşürülür
- Yetersiz bakiye → 400 Bad Request

**Swagger UI:** `http://localhost:5001/swagger`

---

## 🗃 Veritabanı Şeması

```
┌──────────┐     ┌──────────┐     ┌────────────────┐
│   User   │────▶│   Card   │────▶│ CardTransaction│
│          │     │          │     └────────────────┘
│          │     │          │────▶┌────────────────┐
│          │     │          │     │CardSubscription │
└──────────┘     └──────────┘     └───────┬────────┘
     │                                     │
     │           ┌─────────────────────────┘
     │           ▼
     │    ┌──────────────────┐
     │    │SubscriptionPackage│
     │    └──────────────────┘
     │
     ├──▶ CardApplication
     ├──▶ Notification
     ├──▶ SavedCard (Şifreli kredi kartı bilgileri)
     │
     │    ┌──────────┐     ┌──────────┐
     └───▶│   Role   │────▶│ RoleMenu │
          └──────────┘     └────┬─────┘
                                │
                           ┌────▼─────┐
                           │   Menu   │
                           └──────────┘
```

### Kart Tipleri
| Tip | Açıklama |
|-----|----------|
| Tam | Tam ücretli kart |
| Öğrenci | İndirimli öğrenci kartı |
| Anne | Anne kart |
| Sosyal | Sosyal kart |

---

## 🧪 Testler

Proje **xUnit** test framework'ü ve **Moq** mocking kütüphanesi kullanır:

```bash
dotnet test
```

### Test Kapsamı
- **TurnikeController Testleri**
  - Aktif abonelikle geçişte bakiyenin etkilenmemesi
  - Yetersiz bakiyede 400 Bad Request dönmesi
- **CardSubscriptionManager Testleri**
  - Süresi dolmuş aboneliklerin doğru şekilde deaktive edilmesi

---

## 🔒 Güvenlik Özellikleri

- **BCrypt** ile şifre hashleme
- **AES-256** ile kredi kartı numarası şifreleme
- **JWT** ile API kimlik doğrulama
- **Rate Limiting** — Kart ekleme (3/dk), Auth (5/dk), Şifre sıfırlama (2/3dk)
- **Anti-Caching Headers** — Hassas sayfalarda cache önleme
- **Soft Delete** — Veri kaybını önlemek için silme flag'leri
- **Transaction Safety** — Bakiye işlemlerinde veritabanı transaction kullanımı

---

## 📁 Proje Yapısı

```
İstanbulkart/
├── EntitiyLayer/              # Entity, DTO ve Enum tanımları
├── DataAccessLayer/           # Dapper repository'leri, DB bağlantı fabrikası
├── BusinessLayer/             # Servis/Manager'lar, validation, harici servisler
│   ├── ExternalServices/      # İyzico ödeme entegrasyonu
│   ├── Helpers/               # Şifreleme, kart numarası maskeleme
│   ├── Jobs/                  # Hangfire arka plan görevleri
│   ├── Mapping/               # AutoMapper profilleri
│   └── Validators/            # FluentValidation kuralları
├── PresentationLayer/         # ASP.NET Core MVC uygulaması
│   ├── Areas/Admin/           # Admin paneli (Controllers + Views)
│   ├── Controllers/           # Kullanıcı controller'ları
│   ├── Hubs/                  # SignalR hub'ları
│   ├── Middlewares/           # Hata yönetimi middleware
│   ├── ViewComponents/        # Sidebar, bildirim bileşenleri
│   └── Views/                 # Razor view'ları
├── WebApi/                    # REST API (JWT Auth + Swagger)
├── xUnitTestProject.Tests/    # Unit testler
├── docker-compose.yml         # Docker Compose yapılandırması
└── İstanbulkart.sln           # Solution dosyası
```

---

## 🤝 Katkıda Bulunma

Bu proje kişisel gelişim amacıyla oluşturulmuştur. Önerileriniz ve geri bildirimleriniz için issue açabilirsiniz.

---

## 📄 Lisans

Bu proje MIT Lisansı ile lisanslanmıştır.

---

## 👤 Geliştirici

**Berat Cıdacı**

- GitHub: [@BeratCdc](https://github.com/BeratCdc)
