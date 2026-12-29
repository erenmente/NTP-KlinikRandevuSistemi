using System.Data.Common;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using KlinikRandevu.Business.Triyaj;

namespace KlinikRandevu.WinForms.Yardimcilar;

/// <summary>
/// Bilgisayara özel ayarlar. Şifre içerdiği için proje klasöründe değil,
/// Windows kullanıcısının AppData klasöründe durur ve GitHub'a hiç gitmez.
/// </summary>
public class Ayarlar
{
    public static readonly string DosyaYolu = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KlinikRandevu", "ayarlar.json");

    public string Sunucu { get; set; } = "localhost";
    public int Port { get; set; } = 5432;
    public string Veritabani { get; set; } = "klinik_randevu";
    public string KullaniciAdi { get; set; } = "postgres";
    public string Sifre { get; set; } = "";

    /// <summary>console.groq.com adresinden alınan ücretsiz anahtar. Boşsa yapay zeka kullanılmaz.</summary>
    public string GroqAnahtari { get; set; } = "";
    public string GroqModeli { get; set; } = GroqTriyajServisi.VarsayilanModel;

    /// <summary>PostgreSQL'e bağlanmak için gereken bilgilerin tek satırlık hâli.</summary>
    [JsonIgnore]
    public string BaglantiCumlesi
    {
        get
        {
            var parcalar = new DbConnectionStringBuilder
            {
                ["Host"] = Sunucu,
                ["Port"] = Port,
                ["Database"] = Veritabani,
                ["Username"] = KullaniciAdi,
                ["Password"] = Sifre,
                ["Timeout"] = 5
            };
            return parcalar.ConnectionString;
        }
    }

    public static bool KayitliMi()
    {
        return File.Exists(DosyaYolu);
    }

    public static Ayarlar Oku()
    {
        if (!KayitliMi())
            return new Ayarlar();

        try
        {
            return JsonSerializer.Deserialize<Ayarlar>(File.ReadAllText(DosyaYolu)) ?? new Ayarlar();
        }
        catch (JsonException)
        {
            // Dosya bozulmuşsa program çökmesin, bilgiler yeniden sorulsun.
            return new Ayarlar();
        }
    }

    public void Kaydet()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
        string icerik = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(DosyaYolu, icerik);
    }
}
