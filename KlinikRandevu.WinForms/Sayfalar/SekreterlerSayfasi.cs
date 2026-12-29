using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Formlar;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Sayfalar;

public class SekreterlerSayfasi : ListeSayfasi
{
    private readonly Servisler _servisler;

    public SekreterlerSayfasi(Servisler servisler)
    {
        _servisler = servisler;

        SutunEkle(nameof(Sekreter.Ad), "Ad", 180);
        SutunEkle(nameof(Sekreter.Soyad), "Soyad", 180);
        SutunEkle(nameof(Sekreter.KullaniciAdi), "Kullanıcı adı", 180);
    }

    protected override object VerileriGetir()
    {
        return _servisler.Sekreterler.Listele();
    }

    protected override void YeniKayit()
    {
        using SekreterForm form = new SekreterForm(_servisler, new Sekreter());
        form.ShowDialog(this);
    }

    protected override void KaydiDuzenle(object kayit)
    {
        Sekreter sekreter = _servisler.Sekreterler.Getir(((Sekreter)kayit).Id);
        using SekreterForm form = new SekreterForm(_servisler, sekreter);
        form.ShowDialog(this);
    }

    protected override void KaydiSil(object kayit)
    {
        _servisler.Sekreterler.Sil(((Sekreter)kayit).Id);
    }
}
