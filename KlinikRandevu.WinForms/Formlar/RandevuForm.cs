using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Formlar;

/// <summary>
/// Önce şikâyete göre ön değerlendirme yapılır, sonra bölüm, doktor, gün ve boş saat seçilir.
/// Sonuç acilse randevu verilmez, hasta acil servise yönlendirilir.
/// </summary>
public partial class RandevuForm : XtraForm
{
    private readonly Servisler _servisler;
    private readonly bool _hastaKendisiAliyor;
    private OnDegerlendirme? _onDegerlendirme;

    /// <param name="hasta">Randevuyu hastanın kendisi alıyorsa o hasta, sekreter alıyorsa null.</param>
    public RandevuForm(Servisler servisler, Hasta? hasta)
    {
        InitializeComponent();
        _servisler = servisler;
        _hastaKendisiAliyor = hasta != null;

        AramaKutusunuHazirla(hasta);
        SecimKutusunuHazirla(lkpBolum, nameof(Bolum.Ad), "Bölüm");
        SecimKutusunuHazirla(lkpDoktor, nameof(Doktor.GorunenAd), "Doktor");
        lkpBolum.Properties.DataSource = servisler.Bolumler.Listele();

        dtGun.Properties.MinValue = DateTime.Today;
        dtGun.Properties.MaxValue = DateTime.Today.AddMonths(3);
        dtGun.DateTime = DateTime.Today;
        lblBilgi.Text = "Önce bölümü ve doktoru seçin.";
        DegerlendirmeyiSifirla();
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

    /// <summary>Hasta veya şikâyet değişirse eski değerlendirme geçersiz olur.</summary>
    private void DegerlendirmeyiSifirla()
    {
        _onDegerlendirme = null;
        SonucuGoster(
            _hastaKendisiAliyor
                ? "Randevu alabilmek için önce şikâyetinizi yazıp ön değerlendirme yapın."
                : "Şikâyeti yazıp ön değerlendirme yapabilir veya doğrudan bölüm seçebilirsiniz.",
            Color.Empty, Color.Empty);

        // Hasta kendisi alıyorsa değerlendirme zorunlu, sekreter (örneğin kontrol randevusunda) atlayabilir.
        RandevuAlaniniAc(!_hastaKendisiAliyor);
    }

    private void RandevuAlaniniAc(bool acik)
    {
        lkpBolum.Enabled = acik;
        lkpDoktor.Enabled = acik;
        dtGun.Enabled = acik;
        cmbSaat.Enabled = acik;
        btnKaydet.Enabled = acik;
    }

    private void SonucuGoster(string metin, Color zemin, Color yazi)
    {
        lblSonuc.Text = metin;
        lblSonuc.Appearance.BackColor = zemin;
        lblSonuc.Appearance.ForeColor = yazi;
    }

    private void slkHasta_EditValueChanged(object? sender, EventArgs e)
    {
        DegerlendirmeyiSifirla();
    }

    private void memSikayet_EditValueChanged(object? sender, EventArgs e)
    {
        if (_onDegerlendirme != null)
            DegerlendirmeyiSifirla();
    }

    private async void btnDegerlendir_Click(object? sender, EventArgs e)
    {
        if (slkHasta.EditValue is not int hastaId)
        {
            Mesaj.Uyari("Hastayı seçin.");
            return;
        }

        // Cevap gelene kadar pencere donmaz (await), yalnızca bilgiler değiştirilemez.
        btnDegerlendir.Enabled = false;
        slkHasta.Enabled = false;
        memSikayet.Enabled = false;
        btnDegerlendir.Text = "Değerlendiriliyor...";

        try
        {
            Hasta hasta = _servisler.Hastalar.Getir(hastaId);
            _onDegerlendirme = await _servisler.OnDegerlendirmeler.DegerlendirAsync(hasta, memSikayet.Text);
            SonucuIsle(_onDegerlendirme);
        }
        catch (Exception hata)
        {
            Mesaj.Hata(hata);
        }
        finally
        {
            btnDegerlendir.Enabled = true;
            slkHasta.Enabled = !_hastaKendisiAliyor;
            memSikayet.Enabled = true;
            btnDegerlendir.Text = "Ön değerlendirme yap";
        }
    }

    private void SonucuIsle(OnDegerlendirme sonuc)
    {
        if (sonuc.Aciliyet == Aciliyet.Acil)
        {
            SonucuGoster("ACİL: Randevu beklemeyin, en yakın acil servise gidin veya 112'yi arayın.\n" + sonuc.Aciklama,
                Renkler.AcilZemin, Renkler.AcilYazi);
            RandevuAlaniniAc(false);
            Mesaj.Uyari("Bu şikâyet acil görünüyor.\n\nRandevu verilmez. Hastayı acil servise yönlendirin veya 112'yi arayın.");
            return;
        }

        string metin = $"{Metinler.EkranAdi(sonuc.Aciliyet)}: {sonuc.Aciklama}\nDeğerlendiren: {sonuc.Kaynak}. Bu bir tanı değildir.";
        if (_servisler.OnDegerlendirmeler.SonHata != null)
            metin += "\nYapay zekaya ulaşılamadı, kurallar kullanıldı.";

        if (sonuc.Aciliyet == Aciliyet.Oncelikli)
            SonucuGoster(metin, Renkler.OncelikliZemin, Renkler.OncelikliYazi);
        else
            SonucuGoster(metin, Renkler.NormalZemin, Renkler.NormalYazi);

        RandevuAlaniniAc(true);
        lkpBolum.EditValue = sonuc.OnerilenBolumId;
    }

    private void lkpBolum_EditValueChanged(object? sender, EventArgs e)
    {
        lkpDoktor.EditValue = null;

        List<Doktor> doktorlar = lkpBolum.EditValue is int bolumId
            ? _servisler.Doktorlar.BolumdekiDoktorlar(bolumId)
            : new List<Doktor>();
        lkpDoktor.Properties.DataSource = doktorlar;
        SaatleriYukle();

        if (lkpBolum.EditValue != null && doktorlar.Count == 0)
            lblBilgi.Text = "Bu bölümde kayıtlı doktor yok, başka bir bölüm seçin.";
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
            _servisler.Randevular.RandevuAl(hastaId, doktorId, gun, TimeOnly.ParseExact(saat, "HH\\:mm"), _onDegerlendirme?.Id);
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
