namespace KlinikRandevu.Entities;

public class Randevu
{
    public int Id { get; set; }

    public int HastaId { get; set; }
    public Hasta? Hasta { get; set; }

    public int DoktorId { get; set; }
    public Doktor? Doktor { get; set; }

    /// <summary>Randevu ön değerlendirme yapılmadan alındıysa null olur.</summary>
    public int? OnDegerlendirmeId { get; set; }
    public OnDegerlendirme? OnDegerlendirme { get; set; }

    public DateTime TarihSaat { get; set; }

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Planlandi;

    /// <summary>Muayene yapılmadıysa null olur.</summary>
    public Muayene? Muayene { get; set; }
}
