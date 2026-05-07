# 🏨 Otel Kiralama Otomasyonu

Modern C# Windows Forms ile geliştirilmiş profesyonel otel kiralama yönetim sistemi.

## ✨ Özellikler

### 👥 Müşteri Yönetimi
- Müşteri kayıt, güncelleme ve silme
- Ad, soyadı, email, telefon, adres bilgileri
- DataGridView ile tüm müşterileri listeleme

### 🛏️ Oda Yönetimi
- Oda ekleme, güncelleme ve silme
- Oda tipi: Tek Kişi, Çift Kişi, Aile Odası, Lüks
- Kapasite ve fiyat tanımlama
- Durum takibi (Available, Maintenance, Occupied)

### 📅 Rezervasyon Sistemi
- Giriş ve çıkış tarihi seçimi
- Otomatik ücret hesaplama
- Uygun odaları filtreleme
- Çakışan tarihleri otomatik kontrol
- Rezervasyon iptal etme

### 🎨 Modern Tasarım
- Koyu tema (Dark Mode)
- Profesyonel renk paleti
- Responsive butonlar hover efektleri ile
- Segoe UI font kullanımı
- Smooth geçişler

### 💾 Veritabanı
- MySQL veritabanı desteği
- Otomatik tablo oluşturma
- Foreign Key ilişkileri
- Güvenli SQL sorguları (Parameterized Queries)

## 📦 Gereksinimler

- .NET Framework 4.7.2 veya üzeri
- MySQL Server 5.7 veya üzeri
- Visual Studio 2019 veya üzeri

## 🚀 Kurulum

### 1. Projeyi Klonlayın
```bash
git clone https://github.com/tsakarasts6153-coder/hotel-management-system.git
```

### 2. Visual Studio'da Açın
```
hotel-management-system.sln
```

### 3. NuGet Paketi Yükleyin
```powershell
Install-Package MySql.Data -Version 8.0.32
```

### 4. Veritabanı Bağlantısını Ayarlayın
`DatabaseConnection.cs` dosyasında:
```csharp
private static readonly string connectionString = 
    "Server=localhost;Database=hotel_db;Uid=root;Pwd=YOUR_PASSWORD;";
```

### 5. Çalıştırın
```
F5 veya Ctrl+F5
```

## 📋 Proje Yapısı

```
hotel-management-system/
├── DatabaseConnection.cs          # Veritabanı bağlantısı
├── Program.cs                     # Program giriş noktası
├── Models/
│   ├── Customer.cs               # Müşteri modeli
│   ├── Room.cs                   # Oda modeli
│   └── Reservation.cs            # Rezervasyon modeli
├── Services/
│   ├── CustomerService.cs        # Müşteri işlemleri
│   ├── RoomService.cs            # Oda işlemleri
│   └── ReservationService.cs     # Rezervasyon işlemleri
├── Forms/
│   └── MainForm.cs               # Ana form arayüzü
├── packages.config               # NuGet bağımlılıkları
└── README.md                     # Dokümantasyon
```

## 🎨 Renk Paleti

- **Koyu Fon**: #0F0F19
- **Kart Arkaplanı**: #191928
- **Accent Mavi**: #0096FF
- **Accent Yeşil**: #22C55E (Başarı)
- **Accent Kırmızı**: #EF4444 (Uyarı)
- **Accent Mor**: #A855F7 (Bilgi)

## 🔧 Kullanılan Teknolojiler

- C# .NET Framework
- Windows Forms
- MySQL Database
- ADO.NET

## 📝 Lisans

MIT License - Özgürce kullanabilirsiniz

## 👨‍💻 Geliştirici

tsakarasts6153-coder

---

**Sistem başarıyla kuruldu!** 🎉
