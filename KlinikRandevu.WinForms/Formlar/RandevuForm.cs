using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Formlar;

/// <summary>Bölüm, doktor, gün ve boş saat seçilerek randevu alınır.</summary>
public partial class RandevuForm : XtraForm
{
    private readonly Servisler _servisler;

    /// <param name="hasta">Randevuyu hastanın kendisi alıyorsa o hasta, sekreter alıyorsa null.</param>
    public RandevuForm(Servisler servisler, Hasta? hasta)
    {
        InitializeComponent();
        _servisler = servisler;

        AramaKutusunuHazirla(hasta);
        SecimKutusunuHazirla(lkpBolum, nameof(Bolum.Ad), "Bölüm");
        SecimKutusunuHazirla(lkpDoktor, nameof(Doktor.GorunenAd), "Doktor");
        lkpBolum.Properties.DataSource = servisler.Bolumler.Listele();

        dtGun.Properties.MinValue = DateTime.Today;
        dtGun.Properties.MaxValue = DateTime.Today.AddMonths(3);
        dtGun.DateTime = DateTime.Today;
        lblBilgi.Text = "Önce bölümü ve doktoru seçin.";
    }

    private void AramaKutusunuHazirla(Hasta? hasta)
    {
        slkHasta.Properties.DataSource = hasta == null ? _servisler.Hastalar.Listele() : new List<Hasta> { hasta };
        slkHasta.Properties.ValueMember = nameof(Hasta.Id);
        slkHasta.Properties.DisplayMember = nameof(Hasta.GorunenAd);
        slkHastaGorunum.Columns.AddVisible(nameof(Hasta.TcKimlikNo), "TC kimlik no");
        slkHastaGorunum.Columns.AddVisible(nameof(Hasta.GorunenAd), "Ad soyad");
        slkHastaGorunum.Columns.AddVisible(nameof(Hasta.Yas), "Yaş");

        if (hasta != null)
        {
            slkHasta.EditValue = hasta.Id;
            slkHasta.Enabled = false;
        }
    }

    private static void SecimKutusunuHazirla(LookUpEdit kutu, string gorunenAlan, string baslik)
    {
        kutu.Properties.ValueMember = "Id";
        kutu.Properties.DisplayMember = gorunenAlan;
        kutu.Properties.Columns.Add(new LookUpColumnInfo(gorunenAlan, baslik));
    }

    private void lkpBolum_EditValueChanged(object? sender, EventArgs e)
    {
        lkpDoktor.EditValue = null;
        lkpDoktor.Properties.DataSource = lkpBolum.EditValue is int bolumId
            ? _servisler.Doktorlar.BolumdekiDoktorlar(bolumId)
            : null;
        SaatleriYukle();
    }

    private void lkpDoktor_EditValueChanged(object? sender, EventArgs e)
    {
        SaatleriYukle();
    }

    private void dtGun_EditValueChanged(object? sender, EventArgs e)
    {
        SaatleriYukle();
    }

    private void SaatleriYukle()
    {
        cmbSaat.Properties.Items.Clear();
        cmbSaat.EditValue = null;

        if (lkpDoktor.EditValue is not int doktorId)
        {
            lblBilgi.Text = "Önce bölümü ve doktoru seçin.";
            return;
        }

        try
        {
            List<TimeOnly> saatler = _servisler.Randevular.BosSaatler(doktorId, DateOnly.FromDateTime(dtGun.DateTime));
            foreach (TimeOnly saat in saatler)
                cmbSaat.Properties.Items.Add(saat.ToString("HH\\:mm"));

            lblBilgi.Text = saatler.Count > 0
                ? $"Bu gün için {saatler.Count} boş saat var."
                : "Bu gün için boş saat yok, başka bir gün seçin.";
        }
        catch (Exception hata)
        {
            Mesaj.Hata(hata);
        }
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (slkHasta.EditValue is not int hastaId)
        {
            Mesaj.Uyari("Hastayı seçin.");
            return;
        }

        if (lkpDoktor.EditValue is not int doktorId || cmbSaat.EditValue is not string saat)
        {
            Mesaj.Uyari("Doktoru ve saati seçin.");
            return;
        }

        try
        {
            DateOnly gun = DateOnly.FromDateTime(dtGun.DateTime);
            _servisler.Randevular.RandevuAl(hastaId, doktorId, gun, TimeOnly.ParseExact(saat, "HH\\:mm"));
            DialogResult = DialogResult.OK;
            Mesaj.Bilgi($"Randevu alındı: {gun:dd.MM.yyyy} saat {saat}, {lkpDoktor.Text}");
        }
        catch (Exception hata)
        {
            Mesaj.Hata(hata);
            SaatleriYukle();
        }
    }
}
