using KlinikRandevu.Entities;

namespace KlinikRandevu.Business;

public class SekreterServisi : KisiServisi<Sekreter>
{
    public SekreterServisi(string baglantiCumlesi) : base(baglantiCumlesi)
    {
    }

    protected override void Dogrula(Sekreter sekreter)
    {
        base.Dogrula(sekreter);
        HesapZorunlu(sekreter);
    }
}
