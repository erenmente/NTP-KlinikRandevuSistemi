using DevExpress.XtraEditors;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Formlar;

/// <summary>Giriş yapan kişi kendi şifresini burada değiştirir.</summary>
public partial class SifreDegistirForm : XtraForm
{
    private readonly Servisler _servisler;
    private readonly Kisi _kisi;

    public SifreDegistirForm(Servisler servisler, Kisi kisi)
    {
        InitializeComponent();
        _servisler = servisler;
        _kisi = kisi;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (txtYeniSifre.Text != txtYeniSifreTekrar.Text)
        {
            Mesaj.Uyari("İki yeni şifre aynı değil.");
            return;
        }

        try
        {
            _servisler.Giris.SifreDegistir(_kisi.Id, txtMevcutSifre.Text, txtYeniSifre.Text);
            Mesaj.Bilgi("Şifreniz değişti. Bir sonraki girişte yeni şifrenizi kullanın.");
            DialogResult = DialogResult.OK;
        }
        catch (Exception hata)
        {
            Mesaj.Hata(hata);
        }
    }
}
