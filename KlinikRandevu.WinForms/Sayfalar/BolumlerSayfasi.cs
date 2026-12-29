using DevExpress.XtraEditors;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Sayfalar;

public class BolumlerSayfasi : ListeSayfasi
{
    private readonly Servisler _servisler;

    public BolumlerSayfasi(Servisler servisler)
    {
        _servisler = servisler;
        SutunEkle(nameof(Bolum.Ad), "Bölüm adı", 300);
    }

    protected override object VerileriGetir()
    {
        return _servisler.Bolumler.Listele();
    }

    protected override void YeniKayit()
    {
        string? ad = AdSor("");
        if (ad != null)
            _servisler.Bolumler.Ekle(new Bolum { Ad = ad });
    }

    protected override void KaydiDuzenle(object kayit)
    {
        Bolum bolum = _servisler.Bolumler.Getir(((Bolum)kayit).Id);

        string? ad = AdSor(bolum.Ad);
        if (ad != null)
        {
            bolum.Ad = ad;
            _servisler.Bolumler.Guncelle(bolum);
        }
    }

    protected override void KaydiSil(object kayit)
    {
        _servisler.Bolumler.Sil(((Bolum)kayit).Id);
    }

    /// <summary>Kullanıcı vazgeçerse null döner.</summary>
    private static string? AdSor(string eskiAd)
    {
        return XtraInputBox.Show("Bölüm adı:", "Bölüm", eskiAd);
    }
}
