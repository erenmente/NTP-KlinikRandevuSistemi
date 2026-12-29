using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Formlar;

/// <summary>Solda menü, sağda seçilen sayfa. Menü, giriş yapan kişinin rolüne göre dolar.</summary>
public partial class AnaForm : XtraForm
{
    private readonly Servisler _servisler;
    private readonly Kisi _kisi;

    public AnaForm(Servisler servisler, Kisi kisi)
    {
        InitializeComponent();
        _servisler = servisler;
        _kisi = kisi;

        lblKisi.Text = kisi.GorunenAd;
        lblRol.Text = RolAdi(kisi.Rol);

        MenuyuDoldur();
    }

    /// <summary>true ise program kapanmaz, giriş ekranına dönülür.</summary>
    public bool CikisYapildi { get; private set; }

    private void MenuyuDoldur()
    {
        AccordionControlElement cikis = MenuyeEkle("Çıkış yap", "svgimages/outlook%20inspired/close.svg");
        cikis.Click += (_, _) =>
        {
            CikisYapildi = true;
            Close();
        };
    }

    private AccordionControlElement MenuyeEkle(string metin, string simge)
    {
        AccordionControlElement satir = new AccordionControlElement(ElementStyle.Item) { Text = metin };
        satir.ImageOptions.ImageUri.Uri = simge;
        menu.Elements.Add(satir);
        return satir;
    }

    private static string RolAdi(Rol rol)
    {
        return rol switch
        {
            Rol.Yonetici => "Yönetici",
            Rol.Sekreter => "Sekreter",
            Rol.Doktor => "Doktor",
            _ => "Hasta"
        };
    }
}
