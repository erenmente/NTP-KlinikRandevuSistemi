using System.Security.Cryptography;

namespace KlinikRandevu.Business;

/// <summary>Şifreleri geri çevrilemeyecek şekilde karıştırır (hash) ve kontrol eder.</summary>
public static class SifreIslemleri
{
    public const int EnAzUzunluk = 6;

    private const int TuzUzunlugu = 16;
    private const int HashUzunlugu = 32;
    private const int TekrarSayisi = 100_000;

    public static string Hashle(string? sifre)
    {
        if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < EnAzUzunluk)
            throw new IsKuraliHatasi($"Şifre en az {EnAzUzunluk} karakter olmalıdır.");

        // Tuz: her şifreye eklenen rastgele değer. Aynı şifreyi kullanan iki kişinin kaydı farklı görünür.
        byte[] tuz = RandomNumberGenerator.GetBytes(TuzUzunlugu);
        byte[] hash = HashHesapla(sifre, tuz);

        return Convert.ToBase64String(tuz) + "." + Convert.ToBase64String(hash);
    }

    public static bool DogruMu(string sifre, string? kayitliHash)
    {
        if (string.IsNullOrEmpty(kayitliHash))
            return false;

        string[] parcalar = kayitliHash.Split('.');
        byte[] tuz = Convert.FromBase64String(parcalar[0]);
        byte[] beklenen = Convert.FromBase64String(parcalar[1]);

        return CryptographicOperations.FixedTimeEquals(HashHesapla(sifre, tuz), beklenen);
    }

    private static byte[] HashHesapla(string sifre, byte[] tuz)
    {
        return Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, TekrarSayisi, HashAlgorithmName.SHA256, HashUzunlugu);
    }
}
