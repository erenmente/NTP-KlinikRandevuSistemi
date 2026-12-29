using System.Globalization;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Formlar;

/// <summary>Doktorun bilgileri, hesabı ve haftalık çalışma saatleri.</summary>
public partial class DoktorForm : XtraForm
{
    private readonly Servisler _servisler;
    private readonly Doktor _doktor;
    private readonly List<CalismaGunu> _gunler;

    public DoktorForm(Servisler servisler, Doktor doktor)
    {
        InitializeComponent();
        _servisler = servisler;
        _doktor = doktor;

        lkpBolum.Properties.DataSource = servisler.Bolumler.Listele();
        lkpBolum.Properties.ValueMember = nameof(Bolum.Id);
        lkpBolum.Properties.DisplayMember = nameof(Bolum.Ad);
        lkpBolum.Properties.Columns.Add(new LookUpColumnInfo(nameof(Bolum.Ad), "Bölüm"));

        bool yeni = doktor.Id == 0;
        Text = yeni ? "Yeni doktor" : "Doktoru düzenle";
        lblAciklama.Text = yeni ? "Şifre en az 6 karakter olmalıdır." : "Şifreyi değiştirmek istemiyorsanız boş bırakın.";

        txtAd.Text = doktor.Ad;
        txtSoyad.Text = doktor.Soyad;
        txtKullaniciAdi.Text = doktor.KullaniciAdi;
        if (!yeni)
            lkpBolum.EditValue = doktor.BolumId;

        _gunler = GunleriHazirla(yeni ? null : servisler.Doktorlar.CalismaSaatleri(doktor.Id));
        SaatTablosunuHazirla();
    }

    /// <summary>Pazartesiden pazara 7 satır. Yeni doktorda hafta içi 09:00-17:00 seçili gelir.</summary>
    private static List<CalismaGunu> GunleriHazirla(List<CalismaSaati>? kayitliSaatler)
    {
        DateTimeFormatInfo turkce = new CultureInfo("tr-TR").DateTimeFormat;
        List<CalismaGunu> gunler = new List<CalismaGunu>();

        for (int i = 1; i <= 7; i++)
        {
            // DayOfWeek'te pazar 0'dır. % 7 sayesinde sıra pazartesi ile başlar, pazar en sona gelir.
            DayOfWeek gun = (DayOfWeek)(i % 7);
            CalismaGunu satir = new CalismaGunu(gun, turkce.GetDayName(gun));

            if (kayitliSaatler == null)
            {
                satir.Calisiyor = i <= 5;
            }
            else
            {
                CalismaSaati? kayitli = kayitliSaatler.FirstOrDefault(s => s.Gun == gun);
                if (kayitli != null)
                    satir.Doldur(kayitli);
            }

            gunler.Add(satir);
        }
        return gunler;
    }

    private void SaatTablosunuHazirla()
    {
        RepositoryItemComboBox saatSecimi = new RepositoryItemComboBox { TextEditStyle = TextEditStyles.DisableTextEditor };
        for (TimeOnly saat = new TimeOnly(7, 0); saat <= new TimeOnly(22, 0); saat = saat.AddMinutes(30))
            saatSecimi.Items.Add(saat.ToString("HH\\:mm"));
        grdSaatler.RepositoryItems.Add(saatSecimi);

        viewSaatler.Columns.AddVisible(nameof(CalismaGunu.Calisiyor), "Çalışıyor");
        GridColumn gun = viewSaatler.Columns.AddVisible(nameof(CalismaGunu.GunAdi), "Gün");
        gun.OptionsColumn.AllowEdit = false;
        viewSaatler.Columns.AddVisible(nameof(CalismaGunu.Baslangic), "Başlangıç").ColumnEdit = saatSecimi;
        viewSaatler.Columns.AddVisible(nameof(CalismaGunu.Bitis), "Bitiş").ColumnEdit = saatSecimi;

        grdSaatler.DataSource = _gunler;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        // Tabloda yarım kalmış değişiklik varsa önce o işlenir.
        viewSaatler.CloseEditor();
        viewSaatler.UpdateCurrentRow();

        try
        {
            _doktor.Ad = txtAd.Text;
            _doktor.Soyad = txtSoyad.Text;
            _doktor.KullaniciAdi = txtKullaniciAdi.Text;

            if (lkpBolum.EditValue is int bolumId)
                _doktor.BolumId = bolumId;

            List<CalismaSaati> saatler = _gunler.Where(g => g.Calisiyor).Select(g => g.CalismaSaatineCevir()).ToList();
            _servisler.Doktorlar.Kaydet(_doktor, txtSifre.Text, saatler);
            DialogResult = DialogResult.OK;
        }
        catch (Exception hata)
        {
            Mesaj.Hata(hata);
        }
    }
}
