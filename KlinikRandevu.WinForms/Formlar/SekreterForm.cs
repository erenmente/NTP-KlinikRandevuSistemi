using DevExpress.XtraEditors;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Formlar;

public partial class SekreterForm : XtraForm
{
    private readonly Servisler _servisler;
    private readonly Sekreter _sekreter;

    public SekreterForm(Servisler servisler, Sekreter sekreter)
    {
        InitializeComponent();
        _servisler = servisler;
        _sekreter = sekreter;

        bool yeni = sekreter.Id == 0;
        Text = yeni ? "Yeni sekreter" : "Sekreteri düzenle";
        lblAciklama.Text = yeni ? "Şifre en az 6 karakter olmalıdır." : "Şifreyi değiştirmek istemiyorsanız boş bırakın.";

        txtAd.Text = sekreter.Ad;
        txtSoyad.Text = sekreter.Soyad;
        txtKullaniciAdi.Text = sekreter.KullaniciAdi;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            _sekreter.Ad = txtAd.Text;
            _sekreter.Soyad = txtSoyad.Text;
            _sekreter.KullaniciAdi = txtKullaniciAdi.Text;

            _servisler.Sekreterler.Kaydet(_sekreter, txtSifre.Text);
            DialogResult = DialogResult.OK;
        }
        catch (Exception hata)
        {
            Mesaj.Hata(hata);
        }
    }
}
