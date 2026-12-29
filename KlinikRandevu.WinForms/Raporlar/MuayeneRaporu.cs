using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Raporlar;

/// <summary>Bir muayenenin yazdırılabilen ve PDF olarak kaydedilebilen raporu.</summary>
public class MuayeneRaporu : XtraReport
{
    private const float SayfaGenisligi = 627F;

    public MuayeneRaporu(Randevu randevu)
    {
        DisplayName = $"Muayene raporu {randevu.TarihSaat:yyyy-MM-dd}";
        PaperKind = DXPaperKind.A4;
        Margins = new DXMargins(100, 100, 120, 80);
        Font = new DXFont("Segoe UI", 10F);

        Hasta hasta = randevu.Hasta!;
        Doktor doktor = randevu.Doktor!;
        Muayene muayene = randevu.Muayene!;

        XRTable tablo = new XRTable { WidthF = SayfaGenisligi, LocationF = new PointF(0, 90) };
        tablo.BeginInit();
        SatirEkle(tablo, "Hasta", hasta.GorunenAd);
        SatirEkle(tablo, "TC kimlik no", hasta.TcKimlikNo);
        SatirEkle(tablo, "Yaş / cinsiyet", $"{hasta.Yas} / {Metinler.EkranAdi(hasta.Cinsiyet)}");
        SatirEkle(tablo, "Doktor", doktor.GorunenAd);
        SatirEkle(tablo, "Bölüm", doktor.Bolum?.Ad ?? "");
        SatirEkle(tablo, "Muayene tarihi", randevu.TarihSaat.ToString("dd.MM.yyyy HH:mm"));
        SatirEkle(tablo, "Tanı", muayene.Tani);
        SatirEkle(tablo, "Reçete", muayene.Recete);
        SatirEkle(tablo, "Notlar", muayene.Notlar);
        tablo.EndInit();

        XRLabel baslik = new XRLabel
        {
            Text = "Muayene Raporu",
            Font = new DXFont("Segoe UI", 18F, DXFontStyle.Bold),
            SizeF = new SizeF(SayfaGenisligi, 40)
        };
        XRLabel altBaslik = new XRLabel
        {
            Text = $"Klinik Randevu Sistemi, düzenlenme tarihi {DateTime.Now:dd.MM.yyyy HH:mm}",
            ForeColor = Color.DimGray,
            LocationF = new PointF(0, 42),
            SizeF = new SizeF(SayfaGenisligi, 24)
        };

        DetailBand govde = new DetailBand { HeightF = 420 };
        govde.Controls.AddRange(new XRControl[] { baslik, altBaslik, tablo });
        Bands.Add(govde);
    }

    private static void SatirEkle(XRTable tablo, string baslik, string deger)
    {
        XRTableRow satir = new XRTableRow { HeightF = 28 };
        satir.Cells.Add(HucreOlustur(baslik, 0.3, DXFontStyle.Bold));
        satir.Cells.Add(HucreOlustur(deger == "" ? "-" : deger, 0.7, DXFontStyle.Regular));
        tablo.Rows.Add(satir);
    }

    private static XRTableCell HucreOlustur(string metin, double genislikOrani, DXFontStyle yaziStili)
    {
        return new XRTableCell
        {
            Text = metin,
            Weight = genislikOrani,
            Multiline = true,
            Font = new DXFont("Segoe UI", 10F, yaziStili),
            Padding = new PaddingInfo(6, 6, 5, 5),
            Borders = BorderSide.Bottom,
            BorderColor = Color.LightGray
        };
    }
}
