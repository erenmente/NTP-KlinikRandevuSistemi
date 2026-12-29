# Klinik Randevu Sistemi

Yapay zeka destekli klinik randevu ve ön değerlendirme (triyaj) masaüstü uygulaması.
Nesne Tabanlı Programlama dersi dönem projesidir.

> **Durum:** Geliştirme aşamasında. Kayıt ekranları, randevu, muayene ve PDF raporu hazır. Sırada yapay zeka ön değerlendirmesi var.

## Mimari

| Proje | Görevi | Kullandığı projeler |
|---|---|---|
| `KlinikRandevu.WinForms` | Ekranlar | Business, Entities |
| `KlinikRandevu.Business` | İş kuralları | DataAccess, Entities |
| `KlinikRandevu.DataAccess` | Veritabanı işlemleri | Entities |
| `KlinikRandevu.Entities` | Ortak sınıflar (hasta, doktor, randevu...) | Yok |

Ekranlar veritabanına doğrudan erişmez, her istek Business katmanından geçer.

## Teknolojiler

- C# / .NET 10, Windows Forms
- DevExpress WinForms 26.2 (NuGet)
- PostgreSQL 18, Entity Framework Core 10
- Planlanan: Groq API

## Çalıştırma

1. Windows'ta Visual Studio 2026'yı **.NET masaüstü geliştirme** iş yüküyle ve PostgreSQL 18'i kurun.
2. Repoyu klonlayıp `KlinikRandevu.slnx` dosyasını açın.
3. `KlinikRandevu.WinForms` projesini başlangıç projesi yapın ve **F5**'e basın.
4. İlk açılışta program PostgreSQL bağlantı bilgilerini sorar, tabloları kendisi oluşturur ve ilk yönetici hesabını açtırır.

Bağlantı bilgileri repoda değil, bilgisayarınızdaki `%AppData%\KlinikRandevu\ayarlar.json` dosyasında saklanır.
