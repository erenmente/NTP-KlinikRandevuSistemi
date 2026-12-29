using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Formlar;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Sayfalar;

public class DoktorlarSayfasi : ListeSayfasi
{
    private readonly Servisler _servisler;

    public DoktorlarSayfasi(Servisler servisler)
    {
        _servisler = servisler;

        SutunEkle(nameof(Doktor.GorunenAd), "Doktor", 220);
        SutunEkle("Bolum.Ad", "Bölüm", 180);
        SutunEkle(nameof(Doktor.KullaniciAdi), "Kullanıcı adı", 150);
    }

    protected override object VerileriGetir()
    {
        return _servisler.Doktorlar.Listele();
    }

    protected override void YeniKayit()
    {
        using DoktorForm form = new DoktorForm(_servisler, new Doktor());
        form.ShowDialog(this);
    }

    protected override void KaydiDuzenle(object kayit)
    {
        Doktor doktor = _servisler.Doktorlar.Getir(((Doktor)kayit).Id);
        using DoktorForm form = new DoktorForm(_servisler, doktor);
        form.ShowDialog(this);
    }

    protected override void KaydiSil(object kayit)
    {
        _servisler.Doktorlar.Sil(((Doktor)kayit).Id);
    }
}
