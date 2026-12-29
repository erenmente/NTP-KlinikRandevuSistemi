using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Formlar;

/// <summary>Raporu ekranda gösterir, PDF olarak kaydeder veya yazdırır.</summary>
public partial class RaporForm : XtraForm
{
    private readonly XtraReport _rapor;

    public RaporForm(XtraReport rapor)
    {
        InitializeComponent();
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        _rapor = rapor;

        Text = rapor.DisplayName;
        rapor.CreateDocument();
        onizleme.DocumentSource = rapor;
    }

    private void btnPdf_Click(object? sender, EventArgs e)
    {
        using SaveFileDialog kaydet = new SaveFileDialog { Filter = "PDF dosyası|*.pdf", FileName = _rapor.DisplayName + ".pdf" };
        if (kaydet.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            _rapor.ExportToPdf(kaydet.FileName);
            Mesaj.Bilgi("Rapor PDF olarak kaydedildi:\n" + kaydet.FileName);
        }
        catch (Exception hata)
        {
            Mesaj.Hata(hata);
        }
    }

    private void btnYazdir_Click(object? sender, EventArgs e)
    {
        using PrintDialog yaziciSecimi = new PrintDialog { UseEXDialog = true };
        if (yaziciSecimi.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            using ReportPrintTool yazdirma = new ReportPrintTool(_rapor);
            yazdirma.Print(yaziciSecimi.PrinterSettings.PrinterName);
        }
        catch (Exception hata)
        {
            Mesaj.Hata(hata);
        }
    }
}
