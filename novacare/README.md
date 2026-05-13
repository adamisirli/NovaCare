# NovaCareDesk

NovaCareDesk, teknik servis ve müşteri destek taleplerini yönetmek için hazırlanmış C# Windows Forms ve MSSQL tabanlı bir masaüstü uygulamasıdır. Proje daha düzenli bir klasör yapısıyla form, model ve veri erişim katmanlarını ayırır.

## Kullanılan Teknolojiler

- C#
- Windows Forms
- .NET
- MSSQL / SQL Server
- ADO.NET

## Temel Özellikler

- Kullanıcı giriş ekranı
- Ana yönetim paneli
- Servis talebi kayıtları
- Dashboard istatistikleri
- Veritabanı bağlantı ayarları
- Tema ve arayüz yardımcı sınıfları

## Klasör Yapısı

- `NovaCareDesk.sln`: Visual Studio çözüm dosyası.
- `NovaCareDesk/Program.cs`: Uygulama başlangıcı.
- `NovaCareDesk/Forms/LoginForm.cs`: Giriş ekranı.
- `NovaCareDesk/Forms/MainForm.cs`: Ana panel.
- `NovaCareDesk/Forms/UiTheme.cs`: Ortak arayüz renk/stil ayarları.
- `NovaCareDesk/Data/DatabaseHelper.cs`: Veritabanı işlemleri.
- `NovaCareDesk/Data/DatabaseSettings.cs`: Bağlantı ayarları.
- `NovaCareDesk/Models/ServiceRequest.cs`: Servis talebi modeli.
- `NovaCareDesk/Models/DashboardStats.cs`: Dashboard istatistik modeli.

## Kurulum ve Çalıştırma

1. Visual Studio ile `NovaCareDesk.sln` dosyasını açın.
2. NuGet paketlerinin geri yüklendiğinden emin olun.
3. MSSQL/LocalDB bağlantı ayarlarını kontrol edin.
4. Projeyi çalıştırın.

## Notlar

- `.nuget-packages` klasörü yerel paket önbelleği olarak durmaktadır.
- Veritabanı bağlantısı çalışmazsa önce SQL Server servisinin açık olduğunu kontrol edin.
- Geliştirme sırasında `DatabaseSettings.cs` içindeki bağlantı bilgileri bilgisayara göre düzenlenebilir.
