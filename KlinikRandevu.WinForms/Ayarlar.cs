using System.Text.Json;

namespace KlinikRandevu.WinForms;

/// <summary>Bilgisayara özel ayarları (veritabanı şifresi gibi) ayarlar.json dosyasından okur.</summary>
public class Ayarlar
{
    public string BaglantiCumlesi { get; set; } = "";

    public static Ayarlar Oku()
    {
        string dosyaYolu = Path.Combine(AppContext.BaseDirectory, "ayarlar.json");

        if (!File.Exists(dosyaYolu))
            throw new FileNotFoundException("ayarlar.json bulunamadı. ayarlar.ornek.json dosyasını kopyalayıp adını ayarlar.json yapın ve şifrenizi yazın.");

        string icerik = File.ReadAllText(dosyaYolu);
        return JsonSerializer.Deserialize<Ayarlar>(icerik) ?? new Ayarlar();
    }
}
