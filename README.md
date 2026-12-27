# Klinik Randevu Sistemi

Yapay zeka destekli klinik randevu ve ön değerlendirme (triyaj) masaüstü uygulaması.
Nesne Tabanlı Programlama dersi dönem projesidir.

> **Durum:** Geliştirme aşamasında. Katmanlı iskelet ve temel sınıflar (Kisi, Hasta, Doktor) hazır.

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
- Planlanan: DevExpress 26.2, PostgreSQL 18, Entity Framework Core, Groq API

## Çalıştırma

1. Windows'ta Visual Studio 2026'yı **.NET masaüstü geliştirme** iş yüküyle kurun.
2. Repoyu klonlayıp `KlinikRandevu.slnx` dosyasını açın.
3. `KlinikRandevu.WinForms` projesini başlangıç projesi yapın ve **F5**'e basın.
