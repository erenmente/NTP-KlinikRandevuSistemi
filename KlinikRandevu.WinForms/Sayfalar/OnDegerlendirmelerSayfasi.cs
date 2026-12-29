using DevExpress.XtraGrid.Views.Grid;
using KlinikRandevu.Entities;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Sayfalar;

/// <summary>Yapılmış ön değerlendirmeler. Acil çıkanlar kırmızı görünür, sayfadan değişiklik yapılamaz.</summary>
public class OnDegerlendirmelerSayfasi : ListeSayfasi
{
    private readonly Servisler _servisler;

    public OnDegerlendirmelerSayfasi(Servisler servisler)
    {
        _servisler = servisler;

        SutunEkle(nameof(OnDegerlendirme.Tarih), "Tarih", 120, "dd.MM.yyyy HH:mm");
        SutunEkle("Hasta.GorunenAd", "Hasta", 140);
        SutunEkle(nameof(OnDegerlendirme.Sikayet), "Şikâyet", 240);
        SutunEkle(nameof(OnDegerlendirme.Aciliyet), "Aciliyet", 80);
        SutunEkle("OnerilenBolum.Ad", "Önerilen bölüm", 130);
        SutunEkle(nameof(OnDegerlendirme.Kaynak), "Değerlendiren", 130);

        btnYeni.Visible = false;
        btnDuzenle.Visible = false;
        btnSil.Visible = false;
        gorunum.RowStyle += gorunum_RowStyle;
    }

    protected override object VerileriGetir()
    {
        return _servisler.OnDegerlendirmeler.Listele();
    }

    private void gorunum_RowStyle(object? sender, RowStyleEventArgs e)
    {
        if (gorunum.GetRow(e.RowHandle) is OnDegerlendirme { Aciliyet: Aciliyet.Acil })
        {
            e.Appearance.BackColor = Renkler.AcilZemin;
            e.Appearance.ForeColor = Renkler.AcilYazi;
            e.HighPriority = true;
        }
    }
}
