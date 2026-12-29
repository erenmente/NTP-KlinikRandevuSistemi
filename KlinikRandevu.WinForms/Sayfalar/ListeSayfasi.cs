using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Sayfalar;

/// <summary>
/// Tablo ve düğmelerden oluşan liste sayfası. Hastalar, Doktorlar gibi sayfalar bundan türer,
/// yalnızca kendilerine özel kısımları (VerileriGetir, YeniKayit...) override eder.
/// </summary>
public partial class ListeSayfasi : SayfaTemeli
{
    public ListeSayfasi()
    {
        InitializeComponent();
    }

    /// <summary>Tabloda seçili satırdaki kayıt. Seçim yoksa null.</summary>
    protected object? SeciliKayit => gorunum.GetFocusedRow();

    /// <summary>Sil düğmesine basılınca sorulan soru.</summary>
    protected virtual string SilmeSorusu => "Seçili kayıt silinsin mi? Bu işlem geri alınamaz.";

    public override void Yenile()
    {
        Calistir(() => tablo.DataSource = VerileriGetir());
    }

    protected virtual object VerileriGetir()
    {
        return new List<object>();
    }

    protected virtual void YeniKayit()
    {
    }

    protected virtual void KaydiDuzenle(object kayit)
    {
    }

    protected virtual void KaydiSil(object kayit)
    {
    }

    protected GridColumn SutunEkle(string alan, string baslik, int genislik, string? bicim = null)
    {
        GridColumn sutun = gorunum.Columns.AddVisible(alan, baslik);
        sutun.Width = genislik;

        if (bicim != null)
        {
            sutun.DisplayFormat.FormatType = FormatType.Custom;
            sutun.DisplayFormat.FormatString = bicim;
        }
        return sutun;
    }

    protected SimpleButton DugmeEkle(string metin, string simge, Action tiklaninca)
    {
        SimpleButton dugme = new SimpleButton { Text = metin, AutoSize = true, Margin = btnYeni.Margin, Padding = btnYeni.Padding };
        dugme.ImageOptions.ImageUri.Uri = simge;
        dugme.ImageOptions.SvgImageSize = btnYeni.ImageOptions.SvgImageSize;
        dugme.Click += (_, _) => tiklaninca();
        DugmelereEkle(dugme);
        return dugme;
    }

    protected void DugmelereEkle(Control kontrol)
    {
        pnlDugmeler.Controls.Add(kontrol);
    }

    private void btnYeni_Click(object? sender, EventArgs e)
    {
        if (Calistir(YeniKayit))
            Yenile();
    }

    private void btnDuzenle_Click(object? sender, EventArgs e)
    {
        if (SeciliKayit == null)
        {
            Mesaj.Uyari("Önce tablodan bir satır seçin.");
            return;
        }

        if (Calistir(() => KaydiDuzenle(SeciliKayit)))
            Yenile();
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (SeciliKayit == null)
        {
            Mesaj.Uyari("Önce tablodan bir satır seçin.");
            return;
        }

        if (!Mesaj.Onayla(SilmeSorusu))
            return;

        if (Calistir(() => KaydiSil(SeciliKayit)))
            Yenile();
    }

    private void btnPdf_Click(object? sender, EventArgs e)
    {
        using SaveFileDialog kaydet = new SaveFileDialog { Filter = "PDF dosyası|*.pdf", FileName = "liste.pdf" };

        if (kaydet.ShowDialog() == DialogResult.OK && Calistir(() => tablo.ExportToPdf(kaydet.FileName)))
            Mesaj.Bilgi("Liste PDF olarak kaydedildi:\n" + kaydet.FileName);
    }

    private void gorunum_DoubleClick(object? sender, EventArgs e)
    {
        // Yalnızca bir satıra çift tıklandıysa düzenleme açılır, başlığa tıklandıysa açılmaz.
        Point nokta = tablo.PointToClient(MousePosition);
        if (btnDuzenle.Visible && gorunum.CalcHitInfo(nokta).InRow)
            btnDuzenle.PerformClick();
    }

    private void gorunum_CustomColumnDisplayText(object? sender, CustomColumnDisplayTextEventArgs e)
    {
        if (e.Value is Enum deger)
            e.DisplayText = Metinler.EkranAdi(deger);
    }
}
