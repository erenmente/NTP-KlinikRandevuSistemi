using DevExpress.XtraEditors;
using KlinikRandevu.Business;

namespace KlinikRandevu.WinForms.Yardimcilar;

/// <summary>Kullanıcıya gösterilen mesaj pencereleri.</summary>
public static class Mesaj
{
    private const string Baslik = "Klinik Randevu Sistemi";

    public static void Bilgi(string metin)
    {
        XtraMessageBox.Show(metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static void Uyari(string metin)
    {
        XtraMessageBox.Show(metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static bool Onayla(string soru)
    {
        return XtraMessageBox.Show(soru, Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    /// <summary>Kullanıcının düzeltebileceği hataları uyarı, diğerlerini beklenmeyen hata olarak gösterir.</summary>
    public static void Hata(Exception hata)
    {
        if (hata is IsKuraliHatasi or ArgumentException)
        {
            Uyari(hata.Message);
            return;
        }

        XtraMessageBox.Show("Beklenmeyen bir hata oluştu:\n\n" + hata.Message, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
