using DevExpress.XtraEditors;
using KlinikRandevu.WinForms.Yardimcilar;

namespace KlinikRandevu.WinForms.Sayfalar;

/// <summary>Ana ekranın sağında açılan bütün sayfaların ortak temeli.</summary>
public class SayfaTemeli : XtraUserControl
{
    /// <summary>Sayfadaki bilgileri veritabanından yeniden yükler.</summary>
    public virtual void Yenile()
    {
    }

    /// <summary>İşlemi yapar. Hata olursa program çökmez, mesaj gösterilir ve false döner.</summary>
    protected bool Calistir(Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (Exception hata)
        {
            Mesaj.Hata(hata);
            return false;
        }
    }
}
