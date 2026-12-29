using Npgsql;

namespace KlinikRandevu.Business;

/// <summary>Program açılırken veritabanını hazırlar.</summary>
public class VeritabaniServisi : TemelServis
{
    public VeritabaniServisi(string baglantiCumlesi) : base(baglantiCumlesi)
    {
    }

    /// <summary>Eksik tabloları oluşturur. Bağlantı kurulamazsa hata verir.</summary>
    public void Hazirla()
    {
        try
        {
            using var db = Baglan();
            db.TablolariHazirla();
        }
        catch (Exception hata) when ((hata as NpgsqlException ?? hata.InnerException as NpgsqlException) is { } dbHatasi)
        {
            if (dbHatasi.SqlState == PostgresErrorCodes.InvalidPassword)
                throw new IsKuraliHatasi("PostgreSQL kullanıcı adı veya şifresi hatalı.");

            throw new IsKuraliHatasi("PostgreSQL'e bağlanılamadı. Sunucu ve port bilgisini, PostgreSQL'in çalıştığını kontrol edin.\n\n" + dbHatasi.Message);
        }
    }
}
