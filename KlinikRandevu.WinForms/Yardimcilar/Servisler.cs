using KlinikRandevu.Business;

namespace KlinikRandevu.WinForms.Yardimcilar;

/// <summary>Ekranların kullandığı Business servislerini bir arada tutar.</summary>
public class Servisler
{
    public Servisler(Ayarlar ayarlar)
    {
        string baglanti = ayarlar.BaglantiCumlesi;

        Veritabani = new VeritabaniServisi(baglanti);
        Giris = new GirisServisi(baglanti);
    }

    public VeritabaniServisi Veritabani { get; }
    public GirisServisi Giris { get; }
}
