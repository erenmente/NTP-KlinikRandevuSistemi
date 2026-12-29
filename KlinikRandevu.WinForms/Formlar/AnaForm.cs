using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Sayfalar;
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
        if (menu.Elements.Count > 0)
        {
            menu.SelectedElement = menu.Elements[0];
            SayfaAc(menu.Elements[0]);
        }
    }

    /// <summary>true ise program kapanmaz, giriş ekranına dönülür.</summary>
    public bool CikisYapildi { get; private set; }

    private void MenuyuDoldur()
    {
        switch (_kisi.Rol)
        {
            case Rol.Yonetici:
                MenuyeEkle("Doktorlar", "bo_employee", () => new DoktorlarSayfasi(_servisler));
                MenuyeEkle("Bölümler", "bo_department", () => new BolumlerSayfasi(_servisler));
                MenuyeEkle("Sekreterler", "bo_user", () => new SekreterlerSayfasi(_servisler));
                MenuyeEkle("Hastalar", "bo_customer", () => new HastalarSayfasi(_servisler));
                break;

            case Rol.Sekreter:
                MenuyeEkle("Hastalar", "bo_customer", () => new HastalarSayfasi(_servisler));
                break;
        }
    }

    /// <summary>
    /// Menüye bir satır ekler. sayfaOlustur, satıra tıklanınca hangi sayfanın açılacağını söyler;
    /// sayfa ancak o zaman oluşturulur.
    /// </summary>
    private void MenuyeEkle(string metin, string simge, Func<SayfaTemeli> sayfaOlustur)
    {
        AccordionControlElement satir = new AccordionControlElement(ElementStyle.Item) { Text = metin, Tag = sayfaOlustur };
        satir.ImageOptions.ImageUri.Uri = $"svgimages/business%20objects/{simge}.svg";
        satir.Click += (_, _) => SayfaAc(satir);
        menu.Elements.Add(satir);
    }

    private void SayfaAc(AccordionControlElement satir)
    {
        // Önceki sayfa kapatılır, bellekte kalmaz.
        while (pnlSayfa.Controls.Count > 0)
            pnlSayfa.Controls[0].Dispose();

        SayfaTemeli sayfa = ((Func<SayfaTemeli>)satir.Tag!)();
        sayfa.Dock = DockStyle.Fill;
        pnlSayfa.Controls.Add(sayfa);
        lblSayfaBasligi.Text = satir.Text;
        sayfa.Yenile();
    }

    private void btnCikis_Click(object? sender, EventArgs e)
    {
        CikisYapildi = true;
        Close();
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
