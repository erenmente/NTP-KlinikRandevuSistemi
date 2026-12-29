using System.Text.RegularExpressions;
using KlinikRandevu.Entities;
using Microsoft.EntityFrameworkCore;

namespace KlinikRandevu.Business.Triyaj;

/// <summary>
/// Şikâyeti sırayla triyaj servislerine sorar, gelen cevabı kontrol eder ve kaydeder.
/// Yapay zekaya ulaşılamazsa veya cevabı geçersizse sıradaki (kural tabanlı) servise geçer.
/// </summary>
public class OnDegerlendirmeServisi : TemelServis
{
    private const int EnAzSikayetUzunlugu = 5;
    private const int EnFazlaMetinUzunlugu = 1000;

    private readonly List<ITriyajServisi> _triyajServisleri = new();

    public OnDegerlendirmeServisi(string baglantiCumlesi, ITriyajServisi? yapayZeka) : base(baglantiCumlesi)
    {
        if (yapayZeka != null)
            _triyajServisleri.Add(yapayZeka);

        _triyajServisleri.Add(new KuralTriyajServisi());
    }

    /// <summary>Son değerlendirmede yapay zeka kullanılamadıysa nedeni, sorun yoksa null.</summary>
    public string? SonHata { get; private set; }

    public async Task<OnDegerlendirme> DegerlendirAsync(Hasta hasta, string sikayet)
    {
        sikayet = sikayet.Trim();
        if (sikayet.Length < EnAzSikayetUzunlugu)
            throw new IsKuraliHatasi("Şikâyeti birkaç kelimeyle yazın.");
        if (sikayet.Length > EnFazlaMetinUzunlugu)
            throw new IsKuraliHatasi($"Şikâyet en fazla {EnFazlaMetinUzunlugu} karakter olabilir.");

        List<Bolum> bolumler = BolumleriGetir();
        TriyajIstegi istek = new TriyajIstegi(
            KimlikBilgileriniGizle(sikayet, hasta), hasta.Yas, hasta.Cinsiyet, bolumler.Select(b => b.Ad).ToList());

        (TriyajSonucu sonuc, string kaynak) = await ServislereSor(istek);

        // Güvenlik: kurallar acil diyorsa yapay zeka aksini söylese bile acil sayılır.
        if (sonuc.Aciliyet != Aciliyet.Acil && KuralTriyajServisi.AcilMi(sikayet))
            sonuc = sonuc with { Aciliyet = Aciliyet.Acil, Aciklama = "Şikâyette acil belirtiler var." };

        OnDegerlendirme kayit = new OnDegerlendirme
        {
            HastaId = hasta.Id,
            Sikayet = sikayet,
            Aciliyet = sonuc.Aciliyet,
            OnerilenBolumId = bolumler.First(b => b.Ad == sonuc.BolumAdi).Id,
            Aciklama = sonuc.Aciklama,
            Kaynak = kaynak,
            Tarih = DateTime.Now
        };

        using var db = Baglan();
        db.OnDegerlendirmeler.Add(kayit);
        Kaydet(db);
        return kayit;
    }

    public List<OnDegerlendirme> Listele()
    {
        using var db = Baglan();
        return db.OnDegerlendirmeler
            .AsNoTracking()
            .Include(o => o.Hasta)
            .Include(o => o.OnerilenBolum)
            .OrderByDescending(o => o.Tarih)
            .ToList();
    }

    private async Task<(TriyajSonucu Sonuc, string Kaynak)> ServislereSor(TriyajIstegi istek)
    {
        SonHata = null;

        foreach (ITriyajServisi servis in _triyajServisleri)
        {
            try
            {
                TriyajSonucu sonuc = await servis.DegerlendirAsync(istek);
                if (GecerliMi(sonuc, istek))
                    return (sonuc, servis.Ad);

                SonHata = "Gelen cevap geçersiz.";
            }
            catch (Exception hata)
            {
                // İnternet, anahtar veya cevap sorunu hastayı bekletmesin, sıradaki servis denenir.
                SonHata = hata.Message;
            }
        }

        throw new IsKuraliHatasi("Ön değerlendirme yapılamadı.");
    }

    /// <summary>Yapay zekanın cevabına körü körüne güvenilmez, önce burada kontrol edilir.</summary>
    private static bool GecerliMi(TriyajSonucu sonuc, TriyajIstegi istek)
    {
        return Enum.IsDefined(sonuc.Aciliyet)
            && istek.Bolumler.Contains(sonuc.BolumAdi)
            && !string.IsNullOrWhiteSpace(sonuc.Aciklama)
            && sonuc.Aciklama.Length <= EnFazlaMetinUzunlugu;
    }

    /// <summary>KVKK: hasta şikâyetine adını, TC'sini veya telefonunu yazsa bile dışarı gönderilmez.</summary>
    private static string KimlikBilgileriniGizle(string sikayet, Hasta hasta)
    {
        string metin = Regex.Replace(sikayet, @"\d[\d\s().\-]{8,}\d", "***");

        foreach (string ad in new[] { hasta.Ad, hasta.Soyad })
            metin = Regex.Replace(metin, $@"\b{Regex.Escape(ad)}\b", "***", RegexOptions.IgnoreCase);

        return metin;
    }

    private List<Bolum> BolumleriGetir()
    {
        using var db = Baglan();
        List<Bolum> bolumler = db.Bolumler.AsNoTracking().OrderBy(b => b.Ad).ToList();

        if (bolumler.Count == 0)
            throw new IsKuraliHatasi("Önce en az bir bölüm ekleyin.");

        return bolumler;
    }
}
