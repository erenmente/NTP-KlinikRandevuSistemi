namespace KlinikRandevu.Entities;

public class Doktor : Kisi
{
    public int BolumId { get; set; }

    /// <summary>Doktorun çalıştığı bölüm. Henüz yüklenmediyse null olur.</summary>
    public Bolum? Bolum { get; set; }

    public List<CalismaSaati> CalismaSaatleri { get; set; } = new();

    public override Rol Rol => Rol.Doktor;

    public override string GorunenAd => $"Dr. {base.GorunenAd}";
}
