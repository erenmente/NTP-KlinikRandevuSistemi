namespace KlinikRandevu.Entities;

/// <summary>
/// Sistemdeki herkesin ortak özellikleri.
/// abstract olduğu için "new Kisi()" yazılamaz; Hasta, Doktor gibi sınıflar bundan türer.
/// </summary>
public abstract class Kisi
{
    private string _ad = "";
    private string _soyad = "";
    private string? _kullaniciAdi;

    public int Id { get; set; }

    public string Ad
    {
        get => _ad;
        set => _ad = BosOlamaz(value, "Ad");
    }

    public string Soyad
    {
        get => _soyad;
        set => _soyad = BosOlamaz(value, "Soyad");
    }

    /// <summary>Giriş ekranında yazılan ad. Büyük harfle yazılsa da küçük harfle saklanır.</summary>
    public string? KullaniciAdi
    {
        get => _kullaniciAdi;
        set => _kullaniciAdi = string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToLowerInvariant();
    }

    /// <summary>Şifrenin geri çevrilemeyen hâli. Şifrenin kendisi hiçbir yerde saklanmaz.</summary>
    public string? SifreHash { get; set; }

    /// <summary>Her alt sınıf kendi rolünü söylemek zorundadır.</summary>
    public abstract Rol Rol { get; }

    /// <summary>Ekranda görünecek ad. Alt sınıflar isterse değiştirebilir.</summary>
    public virtual string GorunenAd => $"{Ad} {Soyad}";

    private static string BosOlamaz(string deger, string alanAdi)
    {
        if (string.IsNullOrWhiteSpace(deger))
            throw new ArgumentException($"{alanAdi} boş olamaz.");

        return deger.Trim();
    }
}
