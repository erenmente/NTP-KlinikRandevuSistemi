using KlinikRandevu.DataAccess;

namespace KlinikRandevu.Business;

/// <summary>Program açılırken veritabanını hazırlar.</summary>
public class VeritabaniServisi
{
    private readonly string _baglantiCumlesi;

    public VeritabaniServisi(string baglantiCumlesi)
    {
        _baglantiCumlesi = baglantiCumlesi;
    }

    /// <summary>Tabloları hazırlar ve kayıtlı bölüm sayısını döndürür.</summary>
    public int Hazirla()
    {
        using var db = new KlinikDbContext(_baglantiCumlesi);
        db.TablolariHazirla();
        return db.Bolumler.Count();
    }
}
