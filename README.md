# RENTCARE — Premium Araç Kiralama

ASP.NET Core 8 MVC + Entity Framework Core + SQLite ile geliştirilmiş premium araç kiralama web uygulaması.

## Teknolojiler

| Katman | Teknoloji |
|--------|-----------|
| Backend | ASP.NET Core 8, C# |
| ORM | Entity Framework Core (Code-First) |
| Veritabanı | SQLite |
| Frontend | Razor Views, Bootstrap 5.3, Font Awesome 6 |
| Harita | Leaflet.js |
| Kimlik Doğrulama | Session tabanlı (SHA-256 şifre hash) |

## Kurulum

```bash
# 1. Projeyi klonlayın
git clone https://github.com/duyguzengi/premium-rent-a-car.git
cd premium-rent-a-car

# 2. Projeyi çalıştırın (.NET 8 SDK gerekli)
dotnet run

# 3. Tarayıcıda açın
# http://localhost:5052/Rentcare
```

## Proje Yapısı

```
premium-rent-a-car/
├── Controllers/
│   ├── HomeController.cs          # Admin panel
│   ├── RentcareController.cs      # Müşteri arayüzü
│   ├── BrandsController.cs        # Marka CRUD
│   ├── CarsController.cs          # Araç CRUD
│   └── RentalsController.cs       # Kiralama CRUD
├── Models/
│   ├── Brand.cs                   # Marka (1 → N Car)
│   ├── Car.cs                     # Araç (1 → N Rental)
│   ├── Rental.cs                  # Kiralama
│   └── Member.cs                  # Üye
├── Data/
│   ├── RentACarDbContext.cs        # EF Core DbContext
│   └── PremiumRentSeed.cs         # Seed Data
├── Views/
│   ├── Rentcare/                  # Müşteri sayfaları (kırmızı-beyaz tema)
│   ├── Brands/, Cars/, Rentals/   # CRUD sayfaları
│   └── Shared/
│       ├── _RentcareLayout.cshtml # Müşteri layout
│       └── _Layout.cshtml         # Admin layout
├── wwwroot/
│   ├── css/rentcare.css           # Müşteri tema CSS
│   └── js/site.js                 # Ortak JavaScript
└── Program.cs                     # Uygulama başlangıç noktası
```

## Veritabanı Şeması

```
Brand (1) ──→ (N) Car (1) ──→ (N) Rental ←── Member
```

- **Brand**: Marka bilgileri (BMW, Mercedes-AMG, Audi)
- **Car**: Araç detayları (model, yıl, fiyat, görseller, motor, şanzıman)
- **Rental**: Kiralama kayıtları (tarih, fiyat, müşteri bilgileri)
- **Member**: Üye bilgileri (ad, soyad, e-posta, TC, şifre hash)

## Sayfalar

### Müşteri Arayüzü (`/Rentcare`)
| Sayfa | URL |
|-------|-----|
| Ana Sayfa | `/Rentcare` |
| Araçlar | `/Rentcare/Araclar` |
| Araç Detay | `/Rentcare/AracDetay/{id}` |
| Kampanyalar | `/Rentcare/Kampanyalar` |
| Ofisler | `/Rentcare/Ofisler` |
| Hizmetler | `/Rentcare/Hizmetler` |
| Yurt Dışı | `/Rentcare/YurtDisi` |
| Rezervasyon | `/Rentcare/Rezervasyon` |
| İletişim | `/Rentcare/Iletisim` |
| Hakkımızda | `/Rentcare/Hakkimizda` |
| S.S.S. | `/Rentcare/SSS` |
| Gizlilik | `/Rentcare/GizlilikPolitikasi` |
| Bireysel Giriş | `/Rentcare/BireyselGiris` |
| Kurumsal Giriş | `/Rentcare/KurumsalGiris` |
| Üye Ol | `/Rentcare/UyeOl` |
| Profil | `/Rentcare/Profil` |
| Araç Kirala | `/Rentcare/Kirala/{id}` |
| Şifre Sıfırla | `/Rentcare/SifreSifirla` |

### Admin CRUD (`/Brands`, `/Cars`, `/Rentals`)
| Sayfa | URL |
|-------|-----|
| Markalar | `/Brands` |
| Araçlar | `/Cars` |
| Kiralamalar | `/Rentals` |
| Müşteriler | `/Rentcare/Musteriler` |
| Yönetici Kiralamalar | `/Rentcare/YoneticiKiralamalar` |

## Öne Çıkan Özellikler

- Session tabanlı kimlik doğrulama (SHA-256 hash)
- Üye kaydı + profil fotoğrafı + kiralama geçmişi
- Araç filtreleme (marka, yakıt, fiyat sıralaması)
- Interaktif harita (Leaflet.js) ile ofis konumları
- Rezervasyon sorgulama
- Şifre sıfırlama (e-posta + TC doğrulama)
- CSRF koruması (ValidateAntiForgeryToken)
- Responsive tasarım + mobil hamburger menü
- Data Annotations ile form doğrulama
- Global hata yönetimi (GlobalExceptionMiddleware)
- Code-First migration + Seed Data

## Lisans

Bu proje Mersin Üniversitesi Web Programlama dersi kapsamında geliştirilmiştir.
