using KlinikRandevu.DataAccess;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace KlinikRandevu.Business;

/// <summary>Bütün servislerin ortak kısmı: veritabanına bağlanma ve kaydetme.</summary>
public abstract class TemelServis
{
    // Veritabanındaki kural adı -> kullanıcıya gösterilecek mesaj
    private static readonly Dictionary<string, string> KuralMesajlari = new()
    {
        ["IX_Hastalar_TcKimlikNo"] = "Bu TC kimlik numarasıyla kayıtlı bir hasta zaten var.",
        ["IX_Kullanicilar_KullaniciAdi"] = "Bu kullanıcı adı kullanılıyor, başka bir ad seçin.",
        ["IX_Bolumler_Ad"] = "Bu adda bir bölüm zaten var.",
        ["IX_Randevular_DoktorId_TarihSaat"] = "Bu saat az önce doldu, başka bir saat seçin."
    };

    private readonly string _baglantiCumlesi;

    protected TemelServis(string baglantiCumlesi)
    {
        _baglantiCumlesi = baglantiCumlesi;
    }

    internal KlinikDbContext Baglan()
    {
        return new KlinikDbContext(_baglantiCumlesi);
    }

    /// <summary>Değişiklikleri kaydeder, veritabanı hatalarını anlaşılır mesajlara çevirir.</summary>
    internal static void Kaydet(KlinikDbContext db)
    {
        try
        {
            db.SaveChanges();
        }
        catch (DbUpdateException hata) when (hata.InnerException is PostgresException pg)
        {
            if (pg.SqlState == PostgresErrorCodes.UniqueViolation)
                throw new IsKuraliHatasi(KuralMesajlari.GetValueOrDefault(pg.ConstraintName ?? "", "Bu kayıt zaten var."));

            if (pg.SqlState == PostgresErrorCodes.ForeignKeyViolation)
                throw new IsKuraliHatasi("Bu kayıt başka kayıtlarda kullanıldığı için silinemez.");

            throw;
        }
    }
}
