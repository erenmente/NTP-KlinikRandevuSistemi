using DevExpress.XtraEditors;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Formlar;

/// <summary>Program ilk kez açıldığında yönetici hesabını oluşturur.</summary>
public partial class IlkKurulumForm : XtraForm
{
    private readonly Servisler _servisler;

    public IlkKurulumForm(Servisler servisler)
    {
        InitializeComponent();
        _servisler = servisler;
    }

    private void btnOlustur_Click(object? sender, EventArgs e)
    {
        if (txtSifre.Text != txtSifreTekrar.Text)
        {
            Mesaj.Uyari("İki şifre aynı değil.");
            return;
        }

        try
        {
            Yonetici yonetici = new Yonetici
            {
                Ad = txtAd.Text,
                Soyad = txtSoyad.Text,
                KullaniciAdi = txtKullaniciAdi.Text
            };

            _servisler.Giris.IlkYoneticiyiOlustur(yonetici, txtSifre.Text);
            DialogResult = DialogResult.OK;
        }
        catch (Exception hata)
        {
            Mesaj.Hata(hata);
        }
    }
}
