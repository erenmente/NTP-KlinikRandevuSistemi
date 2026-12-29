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

        // Kullanıcı çıkış yaparsa giriş ekranına dönülür, pencereyi kapatırsa program biter.
        bool devam = true;
        while (devam)
        {
            Servisler? servisler = VeritabaninaBaglan();
            if (servisler == null || !IlkKurulumuTamamla(servisler))
                return;

            using GirisForm giris = new GirisForm(servisler);
            if (giris.ShowDialog() != DialogResult.OK)
                return;

            using AnaForm anaForm = new AnaForm(servisler, giris.GirisYapan!);
            Application.Run(anaForm);
            devam = anaForm.CikisYapildi;
        }
    }

    /// <summary>Hiç yönetici yoksa ilk hesabı oluşturtur. Kullanıcı vazgeçerse false döner.</summary>
    private static bool IlkKurulumuTamamla(Servisler servisler)
    {
        if (!servisler.Giris.IlkKurulumGerekliMi())
            return true;

        using IlkKurulumForm kurulum = new IlkKurulumForm(servisler);
        return kurulum.ShowDialog() == DialogResult.OK;
    }

    /// <summary>Bağlantı kurulana kadar bilgileri sorar. Kullanıcı vazgeçerse null döner.</summary>
    private static Servisler? VeritabaninaBaglan()
    {
        bool ayarSor = !Ayarlar.KayitliMi();

        while (true)
        {
            if (ayarSor)
            {
                using AyarlarForm form = new AyarlarForm(Ayarlar.Oku());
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
