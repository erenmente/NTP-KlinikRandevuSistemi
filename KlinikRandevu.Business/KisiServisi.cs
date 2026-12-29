using KlinikRandevu.Entities;

namespace KlinikRandevu.Business;

/// <summary>Sisteme giriş yapabilen kişilerin ortak işlemleri. KayitServisi'ne şifre ekler.</summary>
public abstract class KisiServisi<T> : KayitServisi<T> where T : Kisi
{
    protected KisiServisi(string baglantiCumlesi) : base(baglantiCumlesi)
    {
    }

    public override List<T> Listele()
    {
        return base.Listele().OrderBy(k => k.Ad).ThenBy(k => k.Soyad).ToList();
    }

    /// <summary>Kişiyi kaydeder. Var olan bir kişide şifre boş bırakılırsa eski şifre değişmez.</summary>
    public void Kaydet(T kisi, string? sifre)
    {
        if (!string.IsNullOrEmpty(sifre))
            kisi.SifreHash = SifreIslemleri.Hashle(sifre);

        if (kisi.Id == 0)
            Ekle(kisi);
        else
            Guncelle(kisi);
    }

    protected override void Dogrula(T kisi)
    {
        if (string.IsNullOrEmpty(kisi.Ad) || string.IsNullOrEmpty(kisi.Soyad))
            throw new IsKuraliHatasi("Ad ve soyad boş olamaz.");
    }

    /// <summary>Çalışanlar hesabı olmadan kaydedilemez.</summary>
    protected static void HesapZorunlu(Kisi kisi)
    {
        if (kisi.KullaniciAdi == null)
            throw new IsKuraliHatasi("Kullanıcı adı boş olamaz.");

        if (kisi.SifreHash == null)
            throw new IsKuraliHatasi("Yeni hesap için şifre girin.");
    }
}
