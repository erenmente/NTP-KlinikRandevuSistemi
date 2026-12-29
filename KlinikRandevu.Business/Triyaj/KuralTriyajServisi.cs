using System.Globalization;
using KlinikRandevu.Entities;

namespace KlinikRandevu.Business.Triyaj;

/// <summary>
/// Anahtar kelimelere bakarak değerlendirir. İnternet gerekmez,
/// yapay zekaya ulaşılamadığında onun yerine geçer.
/// </summary>
public class KuralTriyajServisi : ITriyajServisi
{
    private const string GenelBolum = "Dahiliye";

    // Her satırdaki kelime köklerinin hepsi şikâyette geçiyorsa durum acil sayılır.
    private static readonly List<string[]> AcilKurallari = new()
    {
        new[] { "gogs", "agr" },
        new[] { "gogus", "agr" },
        new[] { "gogs", "bask" },
        new[] { "gogs", "sikis" },
        new[] { "kalb", "sikis" },
        new[] { "kalp krizi" },
        new[] { "nefes", "alam" },
        new[] { "nefes", "dar" },
        new[] { "bilinc" },
        new[] { "bayil" },
        new[] { "felc" },
        new[] { "konusam" },
        new[] { "yuz", "kay" },
        new[] { "kanama", "durm" },
        new[] { "zehirlen" },
        new[] { "nobet" },
        new[] { "intihar" },
        new[] { "kendimi oldur" }
    };

    private static readonly List<string> OncelikliKelimeler = new()
    {
        "yuksek ates", "siddetli", "dayanilmaz", "kanama", "kirik", "kirildi", "gorme kayb", "surekli kus"
    };

    // Bölüm adı -> o bölümü düşündüren kelime kökleri
    private static readonly Dictionary<string, string[]> BolumKelimeleri = new()
    {
        ["Kardiyoloji"] = new[] { "kalp", "kalb", "carpinti", "tansiyon", "gogs", "gogus" },
        ["Göz Hastalıkları"] = new[] { "goz", "gorme", "bulanik gor" },
        ["Kulak Burun Boğaz"] = new[] { "kulak", "kulag", "burun", "burnu", "bogaz", "isitme", "bademcik", "sinuzit" },
        ["Ortopedi"] = new[] { "diz", "bel agr", "belim", "sirt", "omuz", "kemik", "eklem", "bilek", "bileg", "bacak", "bacag", "kirik", "kirildi", "burkul" },
        [GenelBolum] = new[] { "mide", "karin", "karn", "ates", "bulanti", "ishal", "halsiz", "oksuruk", "bas agr", "basim" }
    };

    public string Ad => "Kural tabanlı";

    public Task<TriyajSonucu> DegerlendirAsync(TriyajIstegi istek)
    {
        string metin = Sadelestir(istek.Sikayet);
        string bolum = BolumBul(metin, istek.Bolumler);

        TriyajSonucu sonuc;
        if (AcilMi(istek.Sikayet))
            sonuc = new TriyajSonucu(Aciliyet.Acil, bolum, "Şikâyette acil belirtiler var.");
        else if (OncelikliKelimeler.Any(metin.Contains))
            sonuc = new TriyajSonucu(Aciliyet.Oncelikli, bolum, "Şikâyet en yakın boş saate alınmalı.");
        else
            sonuc = new TriyajSonucu(Aciliyet.Normal, bolum, "Şikâyette acil bir belirti görülmedi.");

        return Task.FromResult(sonuc);
    }

    public static bool AcilMi(string sikayet)
    {
        string metin = Sadelestir(sikayet);
        return AcilKurallari.Any(kelimeler => kelimeler.All(metin.Contains));
    }

    private static string BolumBul(string metin, List<string> bolumler)
    {
        string enUygun = bolumler.Contains(GenelBolum) ? GenelBolum : bolumler[0];
        int enCokEslesme = 0;

        foreach (string bolum in bolumler)
        {
            if (!BolumKelimeleri.TryGetValue(bolum, out string[]? kelimeler))
                continue;

            int eslesme = kelimeler.Count(metin.Contains);
            if (eslesme > enCokEslesme)
            {
                enCokEslesme = eslesme;
                enUygun = bolum;
            }
        }
        return enUygun;
    }

    /// <summary>Küçük harfe çevirir ve Türkçe harfleri sadeleştirir: "Göğsüm AĞRIYOR" -> "gogsum agriyor".</summary>
    private static string Sadelestir(string metin)
    {
        return metin.ToLower(new CultureInfo("tr-TR"))
            .Replace('ç', 'c').Replace('ğ', 'g').Replace('ı', 'i')
            .Replace('ö', 'o').Replace('ş', 's').Replace('ü', 'u');
    }
}
