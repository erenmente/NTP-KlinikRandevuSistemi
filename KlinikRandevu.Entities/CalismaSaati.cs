namespace KlinikRandevu.Entities;

/// <summary>Bir doktorun haftanın bir günündeki çalışma saatleri.</summary>
public class CalismaSaati
{
    public int Id { get; set; }

    public int DoktorId { get; set; }

    public DayOfWeek Gun { get; set; }

    public TimeOnly Baslangic { get; set; }

    public TimeOnly Bitis { get; set; }
}
