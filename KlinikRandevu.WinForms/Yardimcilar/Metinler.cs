using KlinikRandevu.Entities;

namespace KlinikRandevu.WinForms.Yardimcilar;

/// <summary>Koddaki enum adlarının ekranda görünecek Türkçe karşılıkları.</summary>
public static class Metinler
{
    private static readonly Dictionary<Enum, string> EkranAdlari = new()
    {
        [Cinsiyet.Kadin] = "Kadın",
        [Cinsiyet.Erkek] = "Erkek",
        [Rol.Yonetici] = "Yönetici",
        [Rol.Sekreter] = "Sekreter",
        [Rol.Doktor] = "Doktor",
        [Rol.Hasta] = "Hasta",
        [RandevuDurumu.Planlandi] = "Planlandı",
        [RandevuDurumu.Tamamlandi] = "Tamamlandı",
        [RandevuDurumu.IptalEdildi] = "İptal edildi",
        [RandevuDurumu.Gelmedi] = "Gelmedi",
        [Aciliyet.Normal] = "Normal",
        [Aciliyet.Oncelikli] = "Öncelikli",
        [Aciliyet.Acil] = "ACİL"
    };

    public static string EkranAdi(Enum deger)
    {
        return EkranAdlari.GetValueOrDefault(deger, deger.ToString());
    }
}
