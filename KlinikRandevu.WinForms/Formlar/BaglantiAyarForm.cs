using DevExpress.XtraEditors;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Formlar;

/// <summary>PostgreSQL bağlantı bilgilerini sorar ve bilgisayara kaydeder.</summary>
public partial class BaglantiAyarForm : XtraForm
{
    private readonly Ayarlar _ayarlar;

    public BaglantiAyarForm(Ayarlar ayarlar)
    {
        InitializeComponent();
        _ayarlar = ayarlar;

        txtSunucu.Text = ayarlar.Sunucu;
        spnPort.Value = ayarlar.Port;
        txtVeritabani.Text = ayarlar.Veritabani;
        txtKullanici.Text = ayarlar.KullaniciAdi;
        txtSifre.Text = ayarlar.Sifre;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        _ayarlar.Sunucu = txtSunucu.Text.Trim();
        _ayarlar.Port = (int)spnPort.Value;
        _ayarlar.Veritabani = txtVeritabani.Text.Trim();
        _ayarlar.KullaniciAdi = txtKullanici.Text.Trim();
        _ayarlar.Sifre = txtSifre.Text;

        try
        {
            _ayarlar.Kaydet();
            DialogResult = DialogResult.OK;
        }
        catch (Exception hata)
        {
            Mesaj.Hata(hata);
        }
    }
}
