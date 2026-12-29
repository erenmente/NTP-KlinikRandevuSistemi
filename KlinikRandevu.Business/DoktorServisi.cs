using KlinikRandevu.Entities;
using Microsoft.EntityFrameworkCore;

namespace KlinikRandevu.Business;

public class DoktorServisi : KisiServisi<Doktor>
{
    public DoktorServisi(string baglantiCumlesi) : base(baglantiCumlesi)
    {
    }

    public override List<Doktor> Listele()
    {
        using var db = Baglan();
        return db.Doktorlar.AsNoTracking().Include(d => d.Bolum).OrderBy(d => d.Ad).ThenBy(d => d.Soyad).ToList();
    }

    public List<Doktor> BolumdekiDoktorlar(int bolumId)
    {
        return Listele().Where(d => d.BolumId == bolumId).ToList();
    }

    public List<CalismaSaati> CalismaSaatleri(int doktorId)
    {
        using var db = Baglan();
        return db.CalismaSaatleri.AsNoTracking().Where(c => c.DoktorId == doktorId).ToList();
    }

    /// <summary>Doktoru ve çalışma saatlerini birlikte kaydeder.</summary>
    public void Kaydet(Doktor doktor, string? sifre, List<CalismaSaati> saatler)
    {
        foreach (CalismaSaati saat in saatler)
        {
            if (saat.Baslangic >= saat.Bitis)
                throw new IsKuraliHatasi("Çalışma saatlerinde bitiş, başlangıçtan sonra olmalıdır.");
        }

        Kaydet(doktor, sifre);

        // Eski saatler silinip yenileri yazılır.
        using var db = Baglan();
        db.CalismaSaatleri.RemoveRange(db.CalismaSaatleri.Where(c => c.DoktorId == doktor.Id));
        foreach (CalismaSaati saat in saatler)
        {
            db.CalismaSaatleri.Add(new CalismaSaati
            {
                DoktorId = doktor.Id,
                Gun = saat.Gun,
                Baslangic = saat.Baslangic,
                Bitis = saat.Bitis
            });
        }
        Kaydet(db);
    }

    protected override void Dogrula(Doktor doktor)
    {
        base.Dogrula(doktor);
        HesapZorunlu(doktor);

        if (doktor.BolumId == 0)
            throw new IsKuraliHatasi("Doktorun bölümünü seçin.");
    }
}
