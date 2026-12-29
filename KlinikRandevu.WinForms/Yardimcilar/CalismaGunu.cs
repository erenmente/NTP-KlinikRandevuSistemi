using KlinikRandevu.Entities;

namespace KlinikRandevu.WinForms.Yardimcilar;

/// <summary>Doktor formundaki çalışma saatleri tablosunun bir satırı.</summary>
public class CalismaGunu
{
    private const string SaatBicimi = "HH\\:mm";

    public CalismaGunu(DayOfWeek gun, string gunAdi)
    {
        Gun = gun;
        GunAdi = gunAdi;
    }

    public DayOfWeek Gun { get; }
    public string GunAdi { get; }
    public bool Calisiyor { get; set; }
    public string Baslangic { get; set; } = "09:00";
    public string Bitis { get; set; } = "17:00";

    public void Doldur(CalismaSaati saat)
    {
        Calisiyor = true;
        Baslangic = saat.Baslangic.ToString(SaatBicimi);
        Bitis = saat.Bitis.ToString(SaatBicimi);
    }

    public CalismaSaati CalismaSaatineCevir()
    {
        return new CalismaSaati
        {
            Gun = Gun,
            Baslangic = TimeOnly.ParseExact(Baslangic, SaatBicimi),
            Bitis = TimeOnly.ParseExact(Bitis, SaatBicimi)
        };
    }
}
