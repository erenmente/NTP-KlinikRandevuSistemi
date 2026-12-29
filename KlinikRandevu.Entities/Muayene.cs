namespace KlinikRandevu.Entities;

/// <summary>Doktorun muayeneden sonra yazdığı bilgiler. Her randevunun en fazla bir muayenesi olur.</summary>
public class Muayene
{
    private string _tani = "";

    public int Id { get; set; }

    public int RandevuId { get; set; }

    public string Tani
    {
        get => _tani;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Tanı boş olamaz.");

            _tani = value.Trim();
        }
    }

    public string Recete { get; set; } = "";

    public string Notlar { get; set; } = "";

    public DateTime KayitTarihi { get; set; }
}
