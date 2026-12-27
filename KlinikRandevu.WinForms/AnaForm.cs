using KlinikRandevu.Business;

namespace KlinikRandevu.WinForms;

public partial class AnaForm : Form
{
    public AnaForm()
    {
        InitializeComponent();
    }

    private void AnaForm_Shown(object? sender, EventArgs e)
    {
        // "Bağlanılıyor" yazısı bekleme başlamadan ekrana çizilsin.
        Refresh();

        try
        {
            Ayarlar ayarlar = Ayarlar.Oku();
            VeritabaniServisi servis = new VeritabaniServisi(ayarlar.BaglantiCumlesi);
            int bolumSayisi = servis.Hazirla();

            lblDurum.Text = $"Veritabanı bağlantısı başarılı. Kayıtlı bölüm sayısı: {bolumSayisi}";
        }
        catch (Exception hata)
        {
            lblDurum.Text = "Veritabanına bağlanılamadı.";
            MessageBox.Show(hata.Message, "Bağlantı hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
