# Klinik Randevu Sistemi

Yapay zeka destekli klinik randevu ve ön değerlendirme (triyaj) masaüstü uygulaması.
Nesne Tabanlı Programlama dersi dönem projesidir.

![Özet ekranı](docs/ekranlar/ozet.png)

**Proje raporu:** [PDF](docs/rapor/Klinik_Randevu_Proje_Raporu.pdf) · [Word](docs/rapor/Klinik_Randevu_Proje_Raporu.docx)

## Özellikler

- **Dört rol:** yönetici, sekreter, doktor ve hasta. Herkes yalnızca kendi işine ait ekranları görür ve kendi şifresini değiştirebilir.
- **Randevu:** doktorun çalışma saatlerine göre 20 dakikalık boş saatler listelenir, aynı saate ikinci randevu verilmez.
- **Ön değerlendirme:** hastanın şikâyetine göre aciliyet ve bölüm önerilir. Acil çıkarsa randevu verilmez, hasta acil servise yönlendirilir.
- **Muayene:** doktor tanı, reçete ve not yazar, hastanın önceki muayenelerini görür.
- **Rapor:** muayene raporu ve bütün listeler PDF olarak kaydedilir.
- **Özet:** yönetici günlük sayıları ve bölümlere göre randevu grafiğini görür.

| Acil uyarısı | Muayene |
|---|---|
| ![Acil uyarısı](docs/ekranlar/acil-uyarisi.png) | ![Muayene](docs/ekranlar/muayene.png) |

## Yapay zeka nasıl kullanılıyor?

1. Şikâyet, yaş ve cinsiyet Groq API'ye gönderilir (`openai/gpt-oss-120b`). Ad, TC kimlik no ve telefon gönderilmez, şikâyetin içinde geçiyorsa gizlenir.
2. Gelen cevap kontrol edilir: aciliyet üç değerden biri, bölüm de klinikte var olan bir bölüm olmalıdır.
3. Cevap geçersizse, internet yoksa veya anahtar girilmemişse program kendi kurallarıyla değerlendirir.
4. Kurallar acil bir belirti bulursa yapay zeka ne derse desin sonuç acildir.

Sonuç bir tanı değildir, yalnızca yönlendirme amaçlıdır.

## Mimari

| Proje | Görevi | Kullandığı projeler |
|---|---|---|
| `KlinikRandevu.WinForms` | Ekranlar ve raporlar | Business, Entities |
| `KlinikRandevu.Business` | İş kuralları, giriş, ön değerlendirme | DataAccess, Entities |
| `KlinikRandevu.DataAccess` | Veritabanı işlemleri | Entities |
| `KlinikRandevu.Entities` | Ortak sınıflar (hasta, doktor, randevu...) | Yok |

Ekranlar veritabanına doğrudan erişmez, her istek Business katmanından geçer.

Nesne tabanlı programlama kavramlarının kodda geçtiği yerler:

| Kavram | Örnek |
|---|---|
| Soyut sınıf ve kalıtım | `Kisi` sınıfından türeyen `Hasta`, `Doktor`, `Sekreter`, `Yonetici` |
| Çok biçimlilik | `GorunenAd` ve `Rol` her kişi türünde farklı sonuç verir |
| Kapsülleme | `Kisi.Ad` ve `Hasta.TcKimlikNo` geçersiz değeri kabul etmez |
| Arayüz | `ITriyajServisi`, onu uygulayan `GroqTriyajServisi` ve `KuralTriyajServisi` |
| Generic sınıf | `KayitServisi<T>`, ondan türeyen `HastaServisi`, `DoktorServisi`... |
| Hata yönetimi | `IsKuraliHatasi` ve ekranlardaki ortak `Calistir` metodu |

## Teknolojiler

- C# / .NET 10, Windows Forms
- DevExpress WinForms 26.2 (NuGet)
- PostgreSQL 18, Entity Framework Core 10
- Groq API
- NSIS (kurulum dosyası)

## Çalıştırma

1. Windows'ta Visual Studio 2026'yı **.NET masaüstü geliştirme** iş yüküyle ve PostgreSQL 18'i kurun.
2. Repoyu klonlayıp `KlinikRandevu.slnx` dosyasını açın.
3. `KlinikRandevu.WinForms` projesini başlangıç projesi yapın ve **F5**'e basın.
4. İlk açılışta program PostgreSQL bağlantı bilgilerini sorar, tabloları kendisi oluşturur ve ilk yönetici hesabını açtırır.
5. İsteğe bağlı: Özet ekranındaki **Örnek veri yükle** düğmesi deneme için uydurma kayıtlar ekler.
6. İsteğe bağlı: yapay zeka için [console.groq.com](https://console.groq.com) adresinden ücretsiz bir anahtar alıp yönetici hesabıyla **Ayarlar** ekranına yazın.

Bağlantı bilgileri ve Groq anahtarı repoda değil, bilgisayarınızdaki `%AppData%\KlinikRandevu\ayarlar.json` dosyasında saklanır.

## Kurulum dosyası (setup .exe) hazırlama

1. NSIS'i kurun: `winget install NSIS.NSIS`
2. `kurulum\kurulum-hazirla.bat` dosyasına çift tıklayın.
3. Oluşan `kurulum\KlinikRandevuKurulum.exe` programı .NET kurulu olmayan bilgisayara da kurar. PostgreSQL ayrıca kurulmalıdır.

Kurulum dosyası DevExpress deneme sürümünü içerdiği için repoda paylaşılmaz.
