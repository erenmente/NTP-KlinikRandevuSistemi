using KlinikRandevu.Entities;

namespace KlinikRandevu.Business.Triyaj;

/// <summary>
/// Şikâyeti değerlendiren her servisin uyması gereken sözleşme.
/// Yapay zeka da kural tabanlı servis de bunu uygular, böylece biri diğerinin yerine geçebilir.
/// </summary>
public interface ITriyajServisi
{
    string Ad { get; }

    Task<TriyajSonucu> DegerlendirAsync(TriyajIstegi istek);
}

/// <summary>Değerlendirme için gönderilen bilgiler. KVKK gereği ad, soyad ve TC yer almaz.</summary>
public record TriyajIstegi(string Sikayet, int Yas, Cinsiyet Cinsiyet, List<string> Bolumler);

public record TriyajSonucu(Aciliyet Aciliyet, string BolumAdi, string Aciklama);
