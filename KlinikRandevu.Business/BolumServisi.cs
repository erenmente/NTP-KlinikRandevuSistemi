using KlinikRandevu.Entities;

namespace KlinikRandevu.Business;

public class BolumServisi : KayitServisi<Bolum>
{
    public BolumServisi(string baglantiCumlesi) : base(baglantiCumlesi)
    {
    }

    public override List<Bolum> Listele()
    {
        return base.Listele().OrderBy(b => b.Ad).ToList();
    }

    protected override void Dogrula(Bolum bolum)
    {
        bolum.Ad = bolum.Ad.Trim();

        if (bolum.Ad == "")
            throw new IsKuraliHatasi("Bölüm adı boş olamaz.");
    }
}
