using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Formlar;

/// <summary>Doktorun tanı, reçete ve not yazdığı ekran. Altta hastanın önceki muayeneleri görünür.</summary>
public partial class MuayeneForm : XtraForm
{
    private readonly Servisler _servisler;
    private readonly Randevu _randevu;

    public MuayeneForm(Servisler servisler, Randevu randevu)
    {
        InitializeComponent();
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        _servisler = servisler;
        _randevu = randevu;

        Hasta hasta = randevu.Hasta!;
        lblHastaBilgisi.Text = $"{hasta.GorunenAd}, {hasta.Yas} yaşında, {Metinler.EkranAdi(hasta.Cinsiyet)}, {randevu.TarihSaat:dd.MM.yyyy HH:mm}";

        OnDegerlendirme? on = randevu.OnDegerlendirme;
        lblSikayet.Text = on == null
            ? "Bu randevu için ön değerlendirme yapılmadı."
            : $"Şikâyet: {on.Sikayet}\nÖn değerlendirme: {Metinler.EkranAdi(on.Aciliyet)}, {on.Aciklama} ({on.Kaynak})";

        if (randevu.Muayene != null)
        {
            txtTani.Text = randevu.Muayene.Tani;
            memRecete.Text = randevu.Muayene.Recete;
            memNotlar.Text = randevu.Muayene.Notlar;
        }

        GridColumn tarih = viewGecmis.Columns.AddVisible(nameof(Randevu.TarihSaat), "Tarih");
        tarih.DisplayFormat.FormatType = FormatType.Custom;
        tarih.DisplayFormat.FormatString = "dd.MM.yyyy";
        viewGecmis.Columns.AddVisible("Doktor.GorunenAd", "Doktor");
        viewGecmis.Columns.AddVisible("Muayene.Tani", "Tanı");
        viewGecmis.Columns.AddVisible("Muayene.Recete", "Reçete");

        // Şu an açık olan muayene geçmişte tekrar gösterilmez.
        grdGecmis.DataSource = servisler.Muayeneler.GecmisMuayeneler(hasta.Id).Where(r => r.Id != randevu.Id).ToList();
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            _servisler.Muayeneler.Kaydet(_randevu.Id, txtTani.Text, memRecete.Text, memNotlar.Text);
            DialogResult = DialogResult.OK;
        }
        catch (Exception hata)
        {
            Mesaj.Hata(hata);
        }
    }
}
