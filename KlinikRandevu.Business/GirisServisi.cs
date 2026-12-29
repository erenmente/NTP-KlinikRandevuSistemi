using KlinikRandevu.Entities;

namespace KlinikRandevu.Business;

/// <summary>Giriş yapma ve ilk yönetici hesabını açma işlemleri.</summary>
public class GirisServisi : TemelServis
{
    public GirisServisi(string baglantiCumlesi) : base(baglantiCumlesi)
    {
    }

    /// <summary>Bilgiler doğruysa giriş yapan kişiyi döndürür.</summary>
    public Kisi GirisYap(string kullaniciAdi, string sifre)
    {
        string aranan = kullaniciAdi.Trim().ToLowerInvariant();

        using var db = Baglan();
        Kisi? kisi = db.Kisiler.FirstOrDefault(k => k.KullaniciAdi == aranan);

        // Hangisinin yanlış olduğu söylenmez, yoksa kullanıcı adları tahmin edilebilir.
        if (kisi == null || !SifreIslemleri.DogruMu(sifre, kisi.SifreHash))
            throw new IsKuraliHatasi("Kullanıcı adı veya şifre hatalı.");

        return kisi;
    }

    /// <summary>Kişinin kendi şifresini değiştirir. Açık kalan ekrandan başkası değiştiremesin diye eski şifre de sorulur.</summary>
    public void SifreDegistir(int kisiId, string mevcutSifre, string yeniSifre)
    {
        using var db = Baglan();
        Kisi kisi = db.Kisiler.Find(kisiId) ?? throw new IsKuraliHatasi("Hesap bulunamadı.");

        if (!SifreIslemleri.DogruMu(mevcutSifre, kisi.SifreHash))
            throw new IsKuraliHatasi("Mevcut şifre hatalı.");

        kisi.SifreHash = SifreIslemleri.Hashle(yeniSifre);
        Kaydet(db);
    }

    /// <summary>Sistemde hiç yönetici yoksa ilk kurulum yapılmalıdır.</summary>
    public bool IlkKurulumGerekliMi()
    {
        using var db = Baglan();
        return !db.Yoneticiler.Any();
    }

    public void IlkYoneticiyiOlustur(Yonetici yonetici, string sifre)
    {
        if (!IlkKurulumGerekliMi())
            throw new IsKuraliHatasi("Yönetici hesabı zaten oluşturulmuş.");

        if (yonetici.KullaniciAdi == null)
            throw new IsKuraliHatasi("Kullanıcı adı boş olamaz.");

        yonetici.SifreHash = SifreIslemleri.Hashle(sifre);

        using var db = Baglan();
        db.Yoneticiler.Add(yonetici);
        Kaydet(db);
    }
}
