using Microsoft.EntityFrameworkCore;

namespace KlinikRandevu.Business;

/// <summary>
/// Ekleme, listeleme, güncelleme ve silme işlemleri bir kez burada yazılır.
/// T yerine Hasta, Doktor, Bolum gibi sınıflar gelir; her biri yalnızca kendi kurallarını ekler.
/// </summary>
public abstract class KayitServisi<T> : TemelServis where T : class
{
    protected KayitServisi(string baglantiCumlesi) : base(baglantiCumlesi)
    {
    }

    public virtual List<T> Listele()
    {
        using var db = Baglan();
        return db.Set<T>().AsNoTracking().ToList();
    }

    public virtual T Getir(int id)
    {
        using var db = Baglan();
        return db.Set<T>().Find(id) ?? throw new IsKuraliHatasi("Kayıt bulunamadı. Silinmiş olabilir.");
    }

    public void Ekle(T kayit)
    {
        Dogrula(kayit);

        using var db = Baglan();
        db.Add(kayit);
        Kaydet(db);
    }

    public void Guncelle(T kayit)
    {
        Dogrula(kayit);

        using var db = Baglan();
        db.Entry(kayit).State = EntityState.Modified;
        Kaydet(db);
    }

    public void Sil(int id)
    {
        T kayit = Getir(id);

        using var db = Baglan();
        db.Remove(kayit);
        Kaydet(db);
    }

    /// <summary>Kaydetmeden önce kuralları kontrol eder, sorun varsa IsKuraliHatasi atar.</summary>
    protected abstract void Dogrula(T kayit);
}
