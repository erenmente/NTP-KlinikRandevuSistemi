using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Formlar;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Sayfalar;

public class HastalarSayfasi : ListeSayfasi
{
    private readonly Servisler _servisler;

    public HastalarSayfasi(Servisler servisler)
    {
        _servisler = servisler;

        SutunEkle(nameof(Hasta.TcKimlikNo), "TC kimlik no", 120);
        SutunEkle(nameof(Hasta.Ad), "Ad", 140);
        SutunEkle(nameof(Hasta.Soyad), "Soyad", 140);
        SutunEkle(nameof(Hasta.Yas), "Yaş", 60);
        SutunEkle(nameof(Hasta.DogumTarihi), "Doğum tarihi", 110);
        SutunEkle(nameof(Hasta.Cinsiyet), "Cinsiyet", 90);
        SutunEkle(nameof(Hasta.Telefon), "Telefon", 130);
    }

    protected override object VerileriGetir()
    {
        return _servisler.Hastalar.Listele();
    }

    protected override void YeniKayit()
    {
        using HastaForm form = new HastaForm(_servisler, new Hasta());
        form.ShowDialog(this);
    }

    protected override void KaydiDuzenle(object kayit)
    {
        // Listedeki kayıt eski kalmış olabilir, en güncel hâli veritabanından alınır.
        Hasta hasta = _servisler.Hastalar.Getir(((Hasta)kayit).Id);
        using HastaForm form = new HastaForm(_servisler, hasta);
        form.ShowDialog(this);
    }

    protected override void KaydiSil(object kayit)
    {
        _servisler.Hastalar.Sil(((Hasta)kayit).Id);
    }
}
