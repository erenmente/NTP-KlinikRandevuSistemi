namespace KlinikRandevu.Entities;

/// <summary>Hastanın şikâyetine göre yapılan ön değerlendirme. Tanı değildir, yalnızca yönlendirir.</summary>
public class OnDegerlendirme
{
    public int Id { get; set; }

    public int HastaId { get; set; }
    public Hasta? Hasta { get; set; }

    public string Sikayet { get; set; } = "";

    public Aciliyet Aciliyet { get; set; }

    public int? OnerilenBolumId { get; set; }
    public Bolum? OnerilenBolum { get; set; }

    public string Aciklama { get; set; } = "";

    /// <summary>Sonucu kimin verdiği: yapay zeka mı, kurallar mı.</summary>
    public string Kaynak { get; set; } = "";

    public DateTime Tarih { get; set; }
}
