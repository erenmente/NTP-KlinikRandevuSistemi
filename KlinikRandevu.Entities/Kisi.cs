namespace KlinikRandevu.Entities;

/// <summary>
/// Sistemdeki herkesin ortak özellikleri.
/// abstract olduğu için "new Kisi()" yazılamaz; Hasta, Doktor gibi sınıflar bundan türer.
/// </summary>
public abstract class Kisi
{
    private string _ad = "";
    private string _soyad = "";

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
