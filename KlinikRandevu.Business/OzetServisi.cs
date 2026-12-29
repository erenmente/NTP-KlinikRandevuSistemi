using KlinikRandevu.Entities;

namespace KlinikRandevu.Business;

public record KlinikOzeti(
    int HastaSayisi,
    int DoktorSayisi,
    int BugunkuRandevuSayisi,
    int AcilSayisi,
    List<BolumYogunlugu> BolumYogunluklari);

public record BolumYogunlugu(string Bolum, int RandevuSayisi);

/// <summary>Yöneticinin özet ekranındaki sayılar.</summary>
public class OzetServisi : TemelServis
{
    public const int GunSayisi = 30;

    public OzetServisi(string baglantiCumlesi) : base(baglantiCumlesi)
    {
    }

    public KlinikOzeti OzetGetir()
    {
        DateTime bugun = DateTime.Today;
        DateTime yarin = bugun.AddDays(1);
        DateTime baslangic = bugun.AddDays(-GunSayisi);

        using var db = Baglan();

        // Her bölüm için son 30 günün iptal edilmemiş randevuları sayılır.
        List<BolumYogunlugu> yogunluklar = db.Bolumler
            .Select(b => new
            {
                b.Ad,
                Sayi = db.Randevular.Count(r => r.Doktor!.BolumId == b.Id
                    && r.TarihSaat >= baslangic && r.TarihSaat < yarin
                    && r.Durum != RandevuDurumu.IptalEdildi)
            })
            .OrderByDescending(b => b.Sayi).ThenBy(b => b.Ad)
            .ToList()
            .Select(b => new BolumYogunlugu(b.Ad, b.Sayi))
            .ToList();

        return new KlinikOzeti(
            db.Hastalar.Count(),
            db.Doktorlar.Count(),
            db.Randevular.Count(r => r.TarihSaat >= bugun && r.TarihSaat < yarin && r.Durum != RandevuDurumu.IptalEdildi),
            db.OnDegerlendirmeler.Count(o => o.Tarih >= baslangic && o.Aciliyet == Aciliyet.Acil),
            yogunluklar);
    }
}
