using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Formlar;

/// <summary>Hasta ekleme ve düzenleme. Giriş ekranındaki "Hasta olarak kaydol" da bu formu kullanır.</summary>
public partial class HastaForm : XtraForm
{
    private readonly Servisler _servisler;
    private readonly Hasta _hasta;
    private readonly bool _kendiKaydi;

    public HastaForm(Servisler servisler, Hasta hasta, bool kendiKaydi = false)
    {
        InitializeComponent();
        _servisler = servisler;
        _hasta = hasta;
        _kendiKaydi = kendiKaydi;

        rdoCinsiyet.Properties.Items.Add(new RadioGroupItem(Cinsiyet.Kadin, "Kadın"));
        rdoCinsiyet.Properties.Items.Add(new RadioGroupItem(Cinsiyet.Erkek, "Erkek"));
        dtDogumTarihi.Properties.MaxValue = DateTime.Today;

        if (hasta.Id == 0)
        {
            Text = kendiKaydi ? "Hasta kaydı" : "Yeni hasta";
            dtDogumTarihi.EditValue = null;
            rdoCinsiyet.EditValue = null;
        }
        else
        {
            Text = "Hastayı düzenle";
            txtTcKimlikNo.Text = hasta.TcKimlikNo;
            txtAd.Text = hasta.Ad;
            txtSoyad.Text = hasta.Soyad;
            dtDogumTarihi.DateTime = hasta.DogumTarihi.ToDateTime(TimeOnly.MinValue);
            rdoCinsiyet.EditValue = hasta.Cinsiyet;
            txtTelefon.Text = hasta.Telefon;
        }

        if (kendiKaydi)
            lblAciklama.Text = "Kaydolduktan sonra TC kimlik numaranız ve şifrenizle giriş yapabilirsiniz.";
        else
            lblAciklama.Text = "Şifre isteğe bağlıdır. Girilirse hasta kendi hesabıyla da randevu alabilir.";
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (_kendiKaydi && txtSifre.Text == "")
        {
            Mesaj.Uyari("Giriş yapabilmek için bir şifre belirleyin.");
            return;
        }

        try
        {
            _hasta.TcKimlikNo = txtTcKimlikNo.Text.Trim();
            _hasta.Ad = txtAd.Text;
            _hasta.Soyad = txtSoyad.Text;
            _hasta.Telefon = txtTelefon.Text.Trim();

            if (dtDogumTarihi.EditValue != null)
                _hasta.DogumTarihi = DateOnly.FromDateTime(dtDogumTarihi.DateTime);

            if (rdoCinsiyet.EditValue is Cinsiyet cinsiyet)
                _hasta.Cinsiyet = cinsiyet;

            _servisler.Hastalar.Kaydet(_hasta, txtSifre.Text);
            DialogResult = DialogResult.OK;
        }
        catch (Exception hata)
        {
            Mesaj.Hata(hata);
        }
    }
}
