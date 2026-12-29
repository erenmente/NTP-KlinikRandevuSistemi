using KlinikRandevu.Entities;

namespace KlinikRandevu.Business;

public class HastaServisi : KisiServisi<Hasta>
{
    public HastaServisi(string baglantiCumlesi) : base(baglantiCumlesi)
    {
    }

    protected override void Dogrula(Hasta hasta)
    {
        base.Dogrula(hasta);

        if (hasta.TcKimlikNo == "")
            throw new IsKuraliHatasi("TC kimlik numarası boş olamaz.");

        if (hasta.DogumTarihi == default)
            throw new IsKuraliHatasi("Doğum tarihini seçin.");

        if (hasta.Cinsiyet == default)
            throw new IsKuraliHatasi("Cinsiyeti seçin.");

        using var db = Baglan();
        if (db.Hastalar.Any(h => h.TcKimlikNo == hasta.TcKimlikNo && h.Id != hasta.Id))
            throw new IsKuraliHatasi("Bu TC kimlik numarasıyla kayıtlı bir hasta zaten var.");

        // Hasta, sisteme TC kimlik numarasıyla girer.
        hasta.KullaniciAdi = hasta.TcKimlikNo;
    }
}
