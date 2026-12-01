# IdentityMail

ASP.NET Core Identity tabanlı, Gmail/Outlook benzeri bir kurumsal iç mesajlaşma sistemi.

> M&Y Yazılım Eğitim Akademi Danışmanlık — 12. Dönem Bootcamp, Akşam Grubu
> **Identity Email Case — PROJE 02**

## Proje Amacı

Kullanıcıların ASP.NET Core Identity ile güvenli şekilde kayıt olup giriş yapabildiği, kendi aralarında
sistem içi mesajlaşabildiği bir web uygulaması. Hesap doğrulama ve şifre sıfırlama işlemleri için
MailKit/MimeKit ile gerçek e-posta gönderimi kullanılır.

## Özellikler

- **Kullanıcı kaydı** — ad, soyad, kullanıcı adı, e-posta, şifre/şifre tekrar; Identity şifre politikası ve form validasyonu
- **E-posta doğrulama** — MailKit/MimeKit ile 6 haneli kod gönderimi, süre sınırı, yeniden gönderim, doğrulanmamış hesapların girişinin engellenmesi
- **Giriş ve güvenlik** — UserManager/SignInManager, "beni hatırla", başarısız giriş denemelerinde hesap kilitleme, `[Authorize]` ile sayfa bazlı erişim kontrolü
- **Şifremi unuttum** — e-posta ile gönderilen tek kullanımlık kodla şifre sıfırlama
- **Gelen kutusu** — okunma durumu, yıldız, arama (gönderen/konu/içerik), yeniden-eskiye sıralama
- **Gönderilenler** — alıcı ve tarih bilgisiyle listeleme, arama
- **Yeni mesaj** — alıcı e-posta kontrolü, CC/BCC, zengin metin (bold/italic/liste) editörü
- **Mesaj detayı** — okundu/okunmadı işaretleme, yanıtlama (Reply), iletme (Forward)
- **Taslaklar** — kaydetme, düzenleme, gönderme, silme
- **Yıldızlı mesajlar** — ekleme/kaldırma, ayrı liste, dinamik sayaç
- **Çöp kutusu** — soft delete, geri yükleme, kalıcı silme (kullanıcıya özel — biri sildiğinde diğer tarafı etkilemez)
- **Etiketler** — İş, Kişisel, Önemli, Eğitim, Finans, Diğer (kullanıcıya özel atama ve filtreleme)
- **Profil yönetimi** — ad/soyad güncelleme, profil fotoğrafı yükleme, şifre değiştirme, navbar'da dinamik profil bilgisi
- **Dashboard** — gelen/gönderilen/okunmamış/yıldızlı/taslak/silinen sayıları ve son 7 günlük mesaj trafiği grafiği (Chart.js)
- **Bildirimler ve yardım** — navbar'da okunmamış mesajlar için anlık bildirim paneli, kısa yardım/SSS paneli
- **Özel hata sayfaları** — 401, 403, 404, 500

## Kullanılan Teknolojiler

ASP.NET Core MVC · ASP.NET Core Identity · Entity Framework Core · Microsoft SQL Server · MailKit · MimeKit · LINQ · Razor · Bootstrap · JavaScript · Chart.js

## Kurulum

### 1. Projeyi klonla

```bash
git clone <repo-url>
cd IdentityMail
```

### 2. Veritabanı bağlantısı

`IdentityMail/appsettings.json` içindeki `ConnectionStrings:DefaultConnection` değerini kendi SQL
Server/LocalDB bağlantına göre düzenle (varsayılan LocalDB ile çalışır).

### 3. SMTP (e-posta) ayarları

E-posta doğrulama ve şifre sıfırlama gerçek SMTP üzerinden gönderilir. **Gerçek SMTP bilgilerini asla
`appsettings.json`'a yazma** — bu dosya repoya gider. Bunun yerine proje kökünde
`appsettings.Development.json` dosyası oluştur (bu dosya `.gitignore`'da, repoya gitmez):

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

### 4. Migration'ları uygula

```bash
cd IdentityMail
dotnet ef database update
```

### 5. Projeyi çalıştır

```bash
dotnet run
```

veya Visual Studio'da `IdentityMail.slnx` dosyasını açıp F5 ile başlat.

## Proje Yapısı

Katmanlı mimari (DAL/BL/EntityLayer ayrımı) kullanılmamıştır; proje tek bir MVC projesi içinde
Controller / Entities / Models / Services / ViewComponents / Views klasörleriyle organize edilmiştir.

```
IdentityMail/
├── Context/          # EF Core DbContext
├── Controllers/       
├── Entities/          # AppUser, Message, MessageRecipient, UserMessageState, MessageLabel, ...
├── Helpers/           # Yardımcı statik metotlar (HTML temizleme vb.)
├── Migrations/
├── Models/            # ViewModel'ler
├── Services/          # EmailSender, Razor view-to-string renderer
├── ViewComponents/    # Sidebar, kullanıcı bilgisi, bildirimler
└── Views/
```

## Not

Bu proje bir bootcamp ödevi olarak geliştirilmiştir, üretim ortamı için tasarlanmamıştır.
