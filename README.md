# IdentityMail

![.NET](https://img.shields.io/badge/.NET-9-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core Identity](https://img.shields.io/badge/ASP.NET%20Core-Identity-512BD4)
![EF Core](https://img.shields.io/badge/Entity%20Framework%20Core-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white)
![MailKit](https://img.shields.io/badge/MailKit-MimeKit-2C3E50)

ASP.NET Core Identity tabanlı, Gmail/Outlook benzeri kurumsal bir iç mesajlaşma sistemi. Kullanıcılar güvenli şekilde kayıt olur, hesabını e-posta ile doğrular ve sistem içinde birbirine mesaj gönderir; hesap doğrulama ve şifre sıfırlama gerçek SMTP üzerinden yapılır.

> Bu proje M&Y Yazılım Eğitim Akademi Danışmanlık, 12. Dönem Bootcamp (Akşam Grubu) kapsamında **Identity Email Case — PROJE 02** ödevi olarak geliştirilmiştir.

## İçindekiler

- [Özellikler](#özellikler)
- [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
- [Ekran Görüntüleri](#ekran-görüntüleri)
- [Proje Yapısı](#proje-yapısı)
- [Kurulum](#kurulum)
- [Notlar](#notlar)

## Özellikler

### Hesap ve Güvenlik

| Özellik | Açıklama |
|---|---|
| Kayıt | Ad, soyad, kullanıcı adı, e-posta, şifre/şifre tekrar; Identity şifre politikası ve form validasyonu |
| E-posta doğrulama | MailKit/MimeKit ile 6 haneli kod gönderimi, süre sınırı, yeniden gönderim, doğrulanmamış hesapların girişinin engellenmesi |
| Giriş | UserManager/SignInManager, "beni hatırla", başarısız denemede hesap kilitleme |
| Şifremi unuttum | E-posta ile gönderilen tek kullanımlık kodla şifre sıfırlama |
| Erişim kontrolü | `[Authorize]` ile sayfa bazlı yetkilendirme, özel 401/403/404/500 hata sayfaları |

### Mesajlaşma

| Özellik | Açıklama |
|---|---|
| Gelen kutusu | Okunma durumu, yıldız, gönderen/konu/içerik araması, yeniden-eskiye sıralama |
| Gönderilenler | Alıcı ve tarih bilgisiyle listeleme, arama |
| Yeni mesaj | Alıcı e-posta kontrolü, CC/BCC, zengin metin (bold/italic/liste) editörü |
| Mesaj detayı | Okundu/okunmadı işaretleme, yanıtlama (Reply), iletme (Forward) |
| Taslaklar | Kaydetme, düzenleme, gönderme, silme |
| Yıldızlı mesajlar | Ekleme/kaldırma, ayrı liste, dinamik sayaç |
| Çöp kutusu | Soft delete, geri yükleme, kalıcı silme — kullanıcıya özel (biri sildiğinde diğer tarafı etkilemez) |
| Etiketler | İş, Kişisel, Önemli, Eğitim, Finans, Diğer — kullanıcıya özel atama ve filtreleme |

### Profil ve Panel

| Özellik | Açıklama |
|---|---|
| Profil yönetimi | Ad/soyad güncelleme, profil fotoğrafı yükleme, şifre değiştirme |
| Navbar | Dinamik profil bilgisi, okunmamış mesajlar için bildirim paneli, yardım/SSS paneli |
| Dashboard | Gelen/gönderilen/okunmamış/yıldızlı/taslak/silinen sayıları, son 7 günlük mesaj trafiği grafiği (Chart.js) |

## Kullanılan Teknolojiler

- **ASP.NET Core MVC**
- **ASP.NET Core Identity** (kullanıcı/rol yönetimi, şifreleme, lockout)
- **Entity Framework Core** (Code First) + **SQL Server**
- **MailKit** & **MimeKit** (SMTP üzerinden gerçek e-posta gönderimi)
- **Bootstrap Icons**, vanilla **JavaScript**, **Chart.js**
- ViewComponent tabanlı navbar/sidebar (kullanıcı bilgisi, bildirimler, menü sayaçları)

## Ekran Görüntüleri

| Giriş | Gelen Kutusu | Yeni Mesaj |
|---|---|---|
| ![Giriş](screenshots/Giriş.png) | ![Gelen Kutusu](screenshots/Gelenkutusu.png) | ![Yeni Mesaj](screenshots/YeniMesaj.png) |

| Mesaj Detayı | Dashboard | Taslaklar |
|---|---|---|
| ![Mesaj Detayı](screenshots/MesajDetay.png) | ![Dashboard](screenshots/Dashboar.png) | ![Taslaklar](screenshots/Taslaklar.png) |

| Yıldızlı Mesajlar | Çöp Kutusu | Kayıt Doğrulama Kodu |
|---|---|---|
| ![Yıldızlı Mesajlar](screenshots/Yıldızlar.png) | ![Çöp Kutusu](screenshots/ÇöpKutusModal.png) | ![Kayıt Doğrulama Kodu](screenshots/KayıtKode.png) |

| Şifremi Unuttum | Profil | Kategori Filtreleme |
|---|---|---|
| ![Şifremi Unuttum](screenshots/SifreUnutum.png) | ![Profil](screenshots/Profilsayfası.png) | ![Kategori Filtreleme](screenshots/Kategorisayfalari.png) |

| 401 — Yetkisiz | 403 — Erişim Engelli | 404 — Bulunamadı |
|---|---|---|
| ![401](screenshots/401Hatası.png) | ![403](screenshots/403Hatası.png) | ![404](screenshots/404Hatası.png) |

| 500 — Sunucu Hatası |
|---|
| ![500](screenshots/500Hatası.png) |

## Proje Yapısı

Katmanlı mimari (DAL/BL/EntityLayer ayrımı) kullanılmamıştır; proje tek bir MVC projesi içinde aşağıdaki klasörlerle organize edilmiştir.

```
IdentityMail/
├── Context/            # EF Core DbContext (EmailContext)
├── Controllers/
├── Entities/            # AppUser, Message, MessageRecipient, UserMessageState, MessageLabel, ...
├── Helpers/              # Yardımcı statik metotlar (HTML temizleme vb.)
├── Migrations/
├── Models/               # ViewModel'ler
├── Services/              # EmailSender, Razor view-to-string renderer
├── ViewComponents/         # Sidebar, kullanıcı bilgisi, bildirimler
├── Views/
└── screenshots/            # README görselleri (uygulama tarafından kullanılmaz)
```

## Kurulum

1. **Projeyi klonla**
   ```bash
   git clone <repo-url>
   cd IdentityMail
   ```

2. **Veritabanı bağlantısı** — `IdentityMail/appsettings.json` içindeki `ConnectionStrings:DefaultConnection`
   değerini kendi SQL Server/LocalDB bilgine göre düzenle (varsayılan LocalDB ile çalışır).

3. **SMTP (e-posta) ayarları** — E-posta doğrulama ve şifre sıfırlama gerçek SMTP üzerinden gönderilir.
   **Gerçek SMTP bilgilerini asla `appsettings.json`'a yazma** — bu dosya repoya gider. Bunun yerine
   proje kökünde `appsettings.Development.json` oluştur (bu dosya `.gitignore`'da, repoya gitmez):

   ```json
   {
     "EmailSettings": {
       "SmtpServer": "smtp.gmail.com",
       "Port": 587,
       "SenderEmail": "senin-email@gmail.com",
       "SenderName": "IdentityMail",
       "SenderPassword": "gmail-uygulama-şifren"
     }
   }
   ```

   > Gmail kullanıyorsan normal hesap şifren değil, Google Hesabı → Güvenlik → Uygulama Şifreleri
   > üzerinden oluşturduğun 16 haneli **uygulama şifresi** gerekir.

4. **Migration'ları uygula**
   ```bash
   cd IdentityMail
   dotnet ef database update
   ```

5. **Projeyi çalıştır**
   ```bash
   dotnet run
   ```
   veya Visual Studio'da `IdentityMail.slnx` dosyasını açıp `F5` ile başlat.

## Notlar

- `wwwroot/uploads/profiles/` klasörü, yüklenen profil fotoğrafları için uygulama tarafından otomatik oluşturulur.
- `screenshots/` klasörü yalnızca bu README için kullanılır, uygulama tarafından hiçbir şekilde sunulmaz/okunmaz.
- Bu proje bir bootcamp ödevi olarak geliştirilmiştir, üretim ortamı için tasarlanmamıştır.
