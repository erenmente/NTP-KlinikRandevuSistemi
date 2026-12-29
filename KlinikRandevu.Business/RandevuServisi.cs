using KlinikRandevu.DataAccess;
using KlinikRandevu.Entities;
using Microsoft.EntityFrameworkCore;

namespace KlinikRandevu.Business;

/// <summary>Boş saatleri bulma, randevu alma, iptal etme ve listeleme.</summary>
public class RandevuServisi : TemelServis
{
    public const int RandevuSuresiDakika = 20;

    public RandevuServisi(string baglantiCumlesi) : base(baglantiCumlesi)
    {
    }

    /// <summary>İki tarih arasındaki randevular. Hasta veya doktor verilirse yalnızca onunkiler gelir.</summary>
    public List<Randevu> Listele(DateOnly baslangic, DateOnly bitis, int? hastaId = null, int? doktorId = null)
    {
        DateTime ilk = baslangic.ToDateTime(TimeOnly.MinValue);
        DateTime son = bitis.AddDays(1).ToDateTime(TimeOnly.MinValue);

        using var db = Baglan();
        IQueryable<Randevu> sorgu = Detayli(db).Where(r => r.TarihSaat >= ilk && r.TarihSaat < son);

        if (hastaId != null)
            sorgu = sorgu.Where(r => r.HastaId == hastaId);

        if (doktorId != null)
            sorgu = sorgu.Where(r => r.DoktorId == doktorId);

        return sorgu.OrderBy(r => r.TarihSaat).ToList();
    }

    public Randevu Getir(int id)
    {
        using var db = Baglan();
        return Detayli(db).FirstOrDefault(r => r.Id == id)
            ?? throw new IsKuraliHatasi("Randevu bulunamadı.");
    }

    /// <summary>Doktorun o gün boş olan saatleri: çalışma saatlerinden dolu ve geçmiş saatler çıkarılır.</summary>
    public List<TimeOnly> BosSaatler(int doktorId, DateOnly gun)
    {
        DateTime gunBasi = gun.ToDateTime(TimeOnly.MinValue);
        DateTime gunSonu = gunBasi.AddDays(1);

        using var db = Baglan();
        List<CalismaSaati> calismaSaatleri = db.CalismaSaatleri
            .Where(c => c.DoktorId == doktorId && c.Gun == gun.DayOfWeek)
            .OrderBy(c => c.Baslangic)
            .ToList();
        List<DateTime> doluSaatler = db.Randevular
            .Where(r => r.DoktorId == doktorId && r.TarihSaat >= gunBasi && r.TarihSaat < gunSonu)
            .Where(r => r.Durum != RandevuDurumu.IptalEdildi)
            .Select(r => r.TarihSaat)
            .ToList();

        List<TimeOnly> bosSaatler = new List<TimeOnly>();
        foreach (CalismaSaati calisma in calismaSaatleri)
        {
            DateTime saat = gun.ToDateTime(calisma.Baslangic);
            DateTime mesaiBitisi = gun.ToDateTime(calisma.Bitis);

            while (saat.AddMinutes(RandevuSuresiDakika) <= mesaiBitisi)
            {
                if (saat > DateTime.Now && !doluSaatler.Contains(saat))
                    bosSaatler.Add(TimeOnly.FromDateTime(saat));

                saat = saat.AddMinutes(RandevuSuresiDakika);
            }
        }
        return bosSaatler;
    }

    public Randevu RandevuAl(int hastaId, int doktorId, DateOnly gun, TimeOnly saat, int? onDegerlendirmeId = null)
    {
        if (onDegerlendirmeId != null)
            AcilDegilseDevamEt(onDegerlendirmeId.Value, hastaId);

        if (!BosSaatler(doktorId, gun).Contains(saat))
            throw new IsKuraliHatasi("Seçilen saat uygun değil, listeden boş bir saat seçin.");

        DateTime tarihSaat = gun.ToDateTime(saat);

        using var db = Baglan();
        bool hastaDolu = db.Randevular.Any(r =>
            r.HastaId == hastaId && r.TarihSaat == tarihSaat && r.Durum == RandevuDurumu.Planlandi);
        if (hastaDolu)
            throw new IsKuraliHatasi("Hastanın aynı saatte başka bir randevusu var.");

        Randevu randevu = new Randevu
        {
            HastaId = hastaId,
            DoktorId = doktorId,
            TarihSaat = tarihSaat,
            OnDegerlendirmeId = onDegerlendirmeId
        };
        db.Randevular.Add(randevu);
        Kaydet(db);
        return randevu;
    }

    /// <summary>Acil çıkan hasta randevu beklememeli, acil servise gitmelidir.</summary>
    private void AcilDegilseDevamEt(int onDegerlendirmeId, int hastaId)
    {
        using var db = Baglan();
        OnDegerlendirme sonuc = db.OnDegerlendirmeler.Find(onDegerlendirmeId)
            ?? throw new IsKuraliHatasi("Ön değerlendirme bulunamadı.");

        if (sonuc.HastaId != hastaId)
            throw new IsKuraliHatasi("Ön değerlendirme başka bir hastaya ait.");

        if (sonuc.Aciliyet == Aciliyet.Acil)
            throw new IsKuraliHatasi("Durum acil görünüyor. Randevu verilemez, hastayı acil servise yönlendirin.");
    }

    public void IptalEt(int randevuId)
    {
        DurumDegistir(randevuId, RandevuDurumu.IptalEdildi);
    }

    public void GelmediIsaretle(int randevuId)
    {
        if (Getir(randevuId).TarihSaat > DateTime.Now)
            throw new IsKuraliHatasi("Saati gelmemiş randevu \"gelmedi\" olarak işaretlenemez.");

        DurumDegistir(randevuId, RandevuDurumu.Gelmedi);
    }

    private void DurumDegistir(int randevuId, RandevuDurumu yeniDurum)
    {
        using var db = Baglan();
        Randevu randevu = db.Randevular.Find(randevuId)
            ?? throw new IsKuraliHatasi("Randevu bulunamadı.");

        if (randevu.Durum != RandevuDurumu.Planlandi)
            throw new IsKuraliHatasi("Yalnızca planlanmış randevuların durumu değiştirilebilir.");

        randevu.Durum = yeniDurum;
        Kaydet(db);
    }

    /// <summary>Randevuyu hastası, doktoru, bölümü ve muayenesiyle birlikte getiren sorgu.</summary>
    internal static IQueryable<Randevu> Detayli(KlinikDbContext db)
    {
        return db.Randevular
            .AsNoTracking()
            .Include(r => r.Hasta)
            .Include(r => r.Doktor!.Bolum)
            .Include(r => r.OnDegerlendirme)
            .Include(r => r.Muayene);
    }
}
