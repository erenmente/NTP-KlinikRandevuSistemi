using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using KlinikRandevu.Business;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Sayfalar;

/// <summary>Yöneticinin açılış sayfası: önemli sayılar ve bölümlere göre randevu grafiği.</summary>
public partial class OzetSayfasi : SayfaTemeli
{
    private readonly Servisler _servisler;
    private readonly Series _seri = new Series("Randevu", ViewType.Bar);

    public OzetSayfasi(Servisler servisler)
    {
        InitializeComponent();
        _servisler = servisler;
        GrafigiHazirla();
    }

    public override void Yenile()
    {
        Calistir(() =>
        {
            KlinikOzeti ozet = _servisler.Ozet.OzetGetir();

            lblHastaSayisi.Text = ozet.HastaSayisi.ToString();
            lblDoktorSayisi.Text = ozet.DoktorSayisi.ToString();
            lblRandevuSayisi.Text = ozet.BugunkuRandevuSayisi.ToString();
            lblAcilSayisi.Text = ozet.AcilSayisi.ToString();
            _seri.DataSource = ozet.BolumYogunluklari;
            EkseniAyarla(ozet.BolumYogunluklari);

            btnOrnekVeri.Visible = _servisler.OrnekVeri.YuklenebilirMi();
        });
    }

    private void GrafigiHazirla()
    {
        _seri.ArgumentDataMember = nameof(BolumYogunlugu.Bolum);
        _seri.ValueDataMembers.AddRange(nameof(BolumYogunlugu.RandevuSayisi));
        _seri.LabelsVisibility = DefaultBoolean.True;
        grafik.Series.Add(_seri);
        grafik.Titles.Add(new ChartTitle { Text = $"Bölümlere göre randevular (son {OzetServisi.GunSayisi} gün)" });

        ((XYDiagram)grafik.Diagram).AxisY.NumericScaleOptions.AutoGrid = false;
    }

    private void EkseniAyarla(List<BolumYogunlugu> yogunluklar)
    {
        // Randevu sayısı buçuklu olamaz: çizgi aralığı en az 1 olur, sayı büyüdükçe açılır.
        int enCok = yogunluklar.Count == 0 ? 0 : yogunluklar.Max(y => y.RandevuSayisi);
        ((XYDiagram)grafik.Diagram).AxisY.NumericScaleOptions.GridSpacing = Math.Max(1, enCok / 5);
    }

    private void btnOrnekVeri_Click(object? sender, EventArgs e)
    {
        string? sifre = XtraInputBox.Show(
            "Uydurma doktor, hasta ve randevular eklenecek.\nÖrnek hesapların ortak şifresi (en az 6 karakter):", "Örnek veri", "");
        if (sifre == null)
            return;

        if (Calistir(() => _servisler.OrnekVeri.Yukle(sifre)))
        {
            Mesaj.Bilgi("Örnek veriler eklendi. Hepsinin şifresi az önce yazdığınız şifredir.\n\n" +
                "Sekreter: sekreter\nDoktorlar: ayse, mehmet, elif, can, deniz\nHastalar: 10000000001 ile 10000000005 arası");
            Yenile();
        }
    }
}
