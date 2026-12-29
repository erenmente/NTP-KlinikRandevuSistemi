using KlinikRandevu.Business;
using KlinikRandevu.Business.Triyaj;

namespace KlinikRandevu.WinForms.Yardimcilar;

/// <summary>Ekranların kullandığı Business servislerini bir arada tutar.</summary>
public class Servisler
{
    public Servisler(Ayarlar ayarlar)
    {
        string baglanti = ayarlar.BaglantiCumlesi;

        Veritabani = new VeritabaniServisi(baglanti);
        Giris = new GirisServisi(baglanti);
        Hastalar = new HastaServisi(baglanti);
        Doktorlar = new DoktorServisi(baglanti);
        Sekreterler = new SekreterServisi(baglanti);
        Bolumler = new BolumServisi(baglanti);
        Randevular = new RandevuServisi(baglanti);
        Muayeneler = new MuayeneServisi(baglanti);
        Ozet = new OzetServisi(baglanti);
        OrnekVeri = new OrnekVeriServisi(baglanti);
        OnDegerlendirmeler = new OnDegerlendirmeServisi(baglanti, YapayZekayiHazirla(ayarlar));
    }

    public VeritabaniServisi Veritabani { get; }
    public GirisServisi Giris { get; }
    public HastaServisi Hastalar { get; }
    public DoktorServisi Doktorlar { get; }
    public SekreterServisi Sekreterler { get; }
    public BolumServisi Bolumler { get; }
    public RandevuServisi Randevular { get; }
    public MuayeneServisi Muayeneler { get; }
    public OzetServisi Ozet { get; }
    public OrnekVeriServisi OrnekVeri { get; }
    public OnDegerlendirmeServisi OnDegerlendirmeler { get; }

    /// <summary>Anahtar girilmemişse null döner, o zaman yalnızca kural tabanlı servis çalışır.</summary>
    private static ITriyajServisi? YapayZekayiHazirla(Ayarlar ayarlar)
    {
        if (ayarlar.GroqAnahtari == "")
            return null;

        return new GroqTriyajServisi(ayarlar.GroqAnahtari, ayarlar.GroqModeli);
    }
}
