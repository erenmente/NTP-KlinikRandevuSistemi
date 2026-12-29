using KlinikRandevu.Entities;
using Microsoft.EntityFrameworkCore;

namespace KlinikRandevu.Business;

/// <summary>Doktorun muayene kaydı ve hastanın geçmiş muayeneleri.</summary>
public class MuayeneServisi : TemelServis
{
    public MuayeneServisi(string baglantiCumlesi) : base(baglantiCumlesi)
    {
    }

    /// <summary>Muayeneyi kaydeder ve randevuyu tamamlandı yapar. Daha önce kaydedildiyse günceller.</summary>
    public void Kaydet(int randevuId, string tani, string recete, string notlar)
    {
        using var db = Baglan();
        Randevu randevu = db.Randevular.Include(r => r.Muayene).FirstOrDefault(r => r.Id == randevuId)
            ?? throw new IsKuraliHatasi("Randevu bulunamadı.");

        if (randevu.Durum is RandevuDurumu.IptalEdildi or RandevuDurumu.Gelmedi)
            throw new IsKuraliHatasi("İptal edilen veya gelinmeyen randevuya muayene yazılamaz.");

        if (randevu.TarihSaat.Date > DateTime.Today)
            throw new IsKuraliHatasi("Randevu günü gelmeden muayene kaydedilemez.");

        randevu.Muayene ??= new Muayene { KayitTarihi = DateTime.Now };
        randevu.Muayene.Tani = tani;
        randevu.Muayene.Recete = recete.Trim();
        randevu.Muayene.Notlar = notlar.Trim();
        randevu.Durum = RandevuDurumu.Tamamlandi;

        Kaydet(db);
    }

    /// <summary>Hastanın muayenesi yapılmış randevuları, en yenisi en üstte.</summary>
    public List<Randevu> GecmisMuayeneler(int hastaId)
    {
        using var db = Baglan();
        return RandevuServisi.Detayli(db)
            .Where(r => r.HastaId == hastaId && r.Muayene != null)
            .OrderByDescending(r => r.TarihSaat)
            .ToList();
    }
}
