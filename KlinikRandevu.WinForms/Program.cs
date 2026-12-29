using System.Globalization;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using KlinikRandevu.WinForms.Formlar;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms;

static class Program
{
    /// <summary>
    /// Programın başladığı yer: veritabanına bağlanır, giriş ekranını, ardından ana ekranı açar.
    /// </summary>
    [STAThread]
    static void Main()
    {
        CultureInfo turkce = new CultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = turkce;
        CultureInfo.DefaultThreadCurrentUICulture = turkce;

        ApplicationConfiguration.Initialize();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 10F);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        TurkceMetinler.Uygula();

        Servisler? servisler = VeritabaninaBaglan();
        if (servisler == null)
            return;

        if (servisler.Giris.IlkKurulumGerekliMi())
        {
            using IlkKurulumForm kurulum = new IlkKurulumForm(servisler);
            if (kurulum.ShowDialog() != DialogResult.OK)
                return;
        }

        // Kullanıcı çıkış yaparsa giriş ekranına dönülür, pencereyi kapatırsa program biter.
        bool devam = true;
        while (devam)
        {
            using GirisForm giris = new GirisForm(servisler);
            if (giris.ShowDialog() != DialogResult.OK)
                return;

            using AnaForm anaForm = new AnaForm(servisler, giris.GirisYapan!);
            Application.Run(anaForm);
            devam = anaForm.CikisYapildi;
        }
    }

    /// <summary>Bağlantı kurulana kadar bilgileri sorar. Kullanıcı vazgeçerse null döner.</summary>
    private static Servisler? VeritabaninaBaglan()
    {
        bool ayarSor = !Ayarlar.KayitliMi();

        while (true)
        {
            if (ayarSor)
            {
                using BaglantiAyarForm form = new BaglantiAyarForm(Ayarlar.Oku());
                if (form.ShowDialog() != DialogResult.OK)
                    return null;
            }

            try
            {
                Servisler servisler = new Servisler(Ayarlar.Oku());
                servisler.Veritabani.Hazirla();
                return servisler;
            }
            catch (Exception hata)
            {
                Mesaj.Hata(hata);
                ayarSor = true;
            }
        }
    }
}
