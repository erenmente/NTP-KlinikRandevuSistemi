using DevExpress.XtraEditors;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Formlar;

public partial class GirisForm : XtraForm
{
    private readonly Servisler _servisler;

    public GirisForm(Servisler servisler)
    {
        InitializeComponent();
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        _servisler = servisler;
    }

    /// <summary>Giriş başarılıysa giren kişi. Rolüne göre ana ekranın menüsü değişir.</summary>
    public Kisi? GirisYapan { get; private set; }

    private void btnGiris_Click(object? sender, EventArgs e)
    {
        try
        {
            GirisYapan = _servisler.Giris.GirisYap(txtKullaniciAdi.Text, txtSifre.Text);
            DialogResult = DialogResult.OK;
        }
        catch (Exception hata)
        {
            Mesaj.Hata(hata);
            txtSifre.Text = "";
            txtSifre.Focus();
        }
    }

    private void btnHastaKaydi_Click(object? sender, EventArgs e)
    {
        Hasta hasta = new Hasta();
        using HastaForm form = new HastaForm(_servisler, hasta, kendiKaydi: true);

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            txtKullaniciAdi.Text = hasta.TcKimlikNo;
            txtSifre.Focus();
            Mesaj.Bilgi("Kaydınız oluşturuldu. Şifrenizle giriş yapabilirsiniz.");
        }
    }
}
