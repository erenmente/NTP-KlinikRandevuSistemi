using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraReports.UI;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Formlar;
using KlinikRandevu.WinForms.Raporlar;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Sayfalar;

/// <summary>
/// Randevu listesi. Doktor ve hasta yalnızca kendi randevularını görür,
/// sekreter ve yönetici hepsini görür. Düğmeler de role göre değişir.
/// </summary>
public class RandevularSayfasi : ListeSayfasi
{
    private const string Bugun = "Bugün";
    private const string Gelecek = "Gelecek randevular";
    private const string Gecmis = "Geçmiş randevular";
    private const string Tumu = "Tümü";

    private readonly Servisler _servisler;
    private readonly Kisi _kisi;
    private readonly ComboBoxEdit _cmbDonem = new ComboBoxEdit();

    public RandevularSayfasi(Servisler servisler, Kisi kisi)
    {
        _servisler = servisler;
        _kisi = kisi;

        SutunEkle(nameof(Randevu.TarihSaat), "Tarih ve saat", 130, "dd.MM.yyyy HH:mm");
        if (kisi is not Hasta)
            SutunEkle("Hasta.GorunenAd", "Hasta", 180);
        if (kisi is not Doktor)
            SutunEkle("Doktor.GorunenAd", "Doktor", 180);
        SutunEkle("Doktor.Bolum.Ad", "Bölüm", 150);
        SutunEkle(nameof(Randevu.Durum), "Durum", 110);

        DugmeleriHazirla();
        DonemSeciminiHazirla();
    }

    protected override string SilmeSorusu => "Seçili randevu iptal edilsin mi?";

    protected override object VerileriGetir()
    {
        DateOnly bugun = DateOnly.FromDateTime(DateTime.Today);
        (DateOnly baslangic, DateOnly bitis) = _cmbDonem.Text switch
        {
            Bugun => (bugun, bugun),
            Gelecek => (bugun, bugun.AddYears(1)),
            Gecmis => (bugun.AddYears(-10), bugun.AddDays(-1)),
            _ => (bugun.AddYears(-10), bugun.AddYears(1))
        };

        int? hastaId = _kisi is Hasta ? _kisi.Id : null;
        int? doktorId = _kisi is Doktor ? _kisi.Id : null;
        return _servisler.Randevular.Listele(baslangic, bitis, hastaId, doktorId);
    }

    protected override void YeniKayit()
    {
        using RandevuForm form = new RandevuForm(_servisler, _kisi as Hasta);
        form.ShowDialog(this);
    }

    /// <summary>Düzenle düğmesi yalnızca doktorda görünür ve muayene ekranını açar.</summary>
    protected override void KaydiDuzenle(object kayit)
    {
        Randevu randevu = _servisler.Randevular.Getir(((Randevu)kayit).Id);
        using MuayeneForm form = new MuayeneForm(_servisler, randevu);
        form.ShowDialog(this);
    }

    protected override void KaydiSil(object kayit)
    {
        _servisler.Randevular.IptalEt(((Randevu)kayit).Id);
    }

    private void DugmeleriHazirla()
    {
        btnYeni.Text = "Yeni randevu";
        btnYeni.Visible = _kisi is not Doktor;

        btnDuzenle.Text = "Muayene";
        btnDuzenle.Visible = _kisi is Doktor;

        btnSil.Text = "İptal et";

        if (_kisi is not Hasta)
            DugmeEkle("Gelmedi", "svgimages/icon%20builder/actions_deletecircled.svg", GelmediIsaretle);

        DugmeEkle("Muayene raporu", "svgimages/business%20objects/bo_report.svg", RaporuGoster);
    }

    private void DonemSeciminiHazirla()
    {
        _cmbDonem.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbDonem.Properties.Items.AddRange(new[] { Bugun, Gelecek, Gecmis, Tumu });
        _cmbDonem.Width = LogicalToDeviceUnits(180);
        _cmbDonem.Margin = new Padding(12, 6, 3, 3);
        _cmbDonem.SelectedItem = _kisi is Hasta ? Tumu : Bugun;
        _cmbDonem.SelectedIndexChanged += (_, _) => Yenile();
        DugmelereEkle(_cmbDonem);
    }

    private void GelmediIsaretle()
    {
        if (SeciliKayit is not Randevu randevu)
        {
            Mesaj.Uyari("Önce tablodan bir satır seçin.");
            return;
        }

        if (Calistir(() => _servisler.Randevular.GelmediIsaretle(randevu.Id)))
            Yenile();
    }

    private void RaporuGoster()
    {
        if (SeciliKayit is not Randevu { Muayene: not null } randevu)
        {
            Mesaj.Uyari("Rapor için muayenesi yapılmış bir randevu seçin.");
            return;
        }

        Calistir(() =>
        {
            using MuayeneRaporu rapor = new MuayeneRaporu(randevu);
            rapor.ExportOptions.PrintPreview.ShowOptionsBeforeExport = false;
            using ReportPrintTool onizleme = new ReportPrintTool(rapor);
            onizleme.PreviewRibbonForm.SaveState = false;
            onizleme.PreviewRibbonForm.WindowState = FormWindowState.Maximized;
            onizleme.ShowRibbonPreviewDialog();
        });
    }
}
