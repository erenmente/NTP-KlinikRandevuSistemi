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
        lblRol.Text = Metinler.EkranAdi(kisi.Rol);

        MenuyuDoldur();
        menu.SelectedElement = menu.Elements[0];
        SayfaAc(menu.Elements[0]);
    }

    /// <summary>true ise program kapanmaz, giriş ekranına dönülür.</summary>
    public bool CikisYapildi { get; private set; }

    private void MenuyuDoldur()
    {
        // Randevular herkeste var, sayfa kimin açtığına göre kendini ayarlar.
        MenuyeEkle(_kisi is Hasta or Doktor ? "Randevularım" : "Randevular", "bo_scheduler", () => new RandevularSayfasi(_servisler, _kisi));

        if (_kisi.Rol is Rol.Sekreter or Rol.Yonetici)
            MenuyeEkle("Hastalar", "bo_customer", () => new HastalarSayfasi(_servisler));

        if (_kisi.Rol == Rol.Yonetici)
        {
            MenuyeEkle("Doktorlar", "bo_employee", () => new DoktorlarSayfasi(_servisler));
            MenuyeEkle("Bölümler", "bo_department", () => new BolumlerSayfasi(_servisler));
            MenuyeEkle("Sekreterler", "bo_user", () => new SekreterlerSayfasi(_servisler));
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
}
