using KlinikRandevu.Entities;

namespace KlinikRandevu.Business;

/// <summary>Sunum ve deneme için uydurma kayıtlar oluşturur. Yalnızca boş sistemde çalışır.</summary>
public class OrnekVeriServisi : TemelServis
{
    public OrnekVeriServisi(string baglantiCumlesi) : base(baglantiCumlesi)
    {
    }

    public bool YuklenebilirMi()
    {
        using var db = Baglan();
        return !db.Doktorlar.Any() && !db.Hastalar.Any();
    }

    /// <param name="ortakSifre">Oluşturulan bütün örnek hesapların şifresi.</param>
    public void Yukle(string ortakSifre)
    {
        if (!YuklenebilirMi())
            throw new IsKuraliHatasi("Sistemde kayıt varken örnek veri yüklenemez.");

        using var db = Baglan();
        Dictionary<string, Bolum> bolumler = db.Bolumler.ToDictionary(b => b.Ad);
        if (bolumler.Count == 0)
            throw new IsKuraliHatasi("Önce en az bir bölüm ekleyin.");

        List<Doktor> doktorlar = new()
        {
            DoktorOlustur("Ayşe", "Yılmaz", "ayse", "Kardiyoloji", bolumler, ortakSifre),
            DoktorOlustur("Mehmet", "Demir", "mehmet", "Dahiliye", bolumler, ortakSifre),
            DoktorOlustur("Elif", "Şahin", "elif", "Göz Hastalıkları", bolumler, ortakSifre),
            DoktorOlustur("Can", "Öztürk", "can", "Kulak Burun Boğaz", bolumler, ortakSifre),
            DoktorOlustur("Deniz", "Arslan", "deniz", "Ortopedi", bolumler, ortakSifre)
        };

        // TC numaraları uydurmadır, gerçek kişilere ait olamayacak şekilde seçildi.
        List<Hasta> hastalar = new()
        {
            HastaOlustur("10000000001", "Ali", "Kaya", new DateOnly(1990, 2, 1), Cinsiyet.Erkek, ortakSifre),
            HastaOlustur("10000000002", "Fatma", "Işık", new DateOnly(2006, 12, 30), Cinsiyet.Kadin, ortakSifre),
            HastaOlustur("10000000003", "Hasan", "Çelik", new DateOnly(1958, 7, 14), Cinsiyet.Erkek, ortakSifre),
            HastaOlustur("10000000004", "Zehra", "Güneş", new DateOnly(1984, 11, 3), Cinsiyet.Kadin, ortakSifre),
            HastaOlustur("10000000005", "Emre", "Aydın", new DateOnly(2001, 4, 22), Cinsiyet.Erkek, ortakSifre)
        };

        db.Sekreterler.Add(new Sekreter
        {
            Ad = "Selin",
            Soyad = "Koç",
            KullaniciAdi = "sekreter",
            SifreHash = SifreIslemleri.Hashle(ortakSifre)
        });
        db.Doktorlar.AddRange(doktorlar);
        db.Hastalar.AddRange(hastalar);

        db.Randevular.AddRange(GecmisRandevular(doktorlar, hastalar));

        // Bugün ve yarın için planlanmış randevular
        for (int i = 0; i < doktorlar.Count; i++)
        {
            db.Randevular.Add(RandevuOlustur(hastalar[i], doktorlar[i], DateTime.Today.AddHours(9 + i)));
            db.Randevular.Add(RandevuOlustur(hastalar[i], doktorlar[(i + 1) % doktorlar.Count], DateTime.Today.AddDays(1).AddHours(10)));
        }

        db.OnDegerlendirmeler.AddRange(
            DegerlendirmeOlustur(hastalar[2], "Göğsümde baskı var, sol koluma vuruyor", Aciliyet.Acil, bolumler.GetValueOrDefault("Kardiyoloji"), 6),
            DegerlendirmeOlustur(hastalar[4], "Bileğimi burktum, yürürken ağrıyor", Aciliyet.Normal, bolumler.GetValueOrDefault("Ortopedi"), 10));

        Kaydet(db);
    }

    private static List<Randevu> GecmisRandevular(List<Doktor> doktorlar, List<Hasta> hastalar)
    {
        // (kaç gün önce, hasta sırası, doktor sırası, tanı, reçete)
        List<(int Gun, int Hasta, int Doktor, string Tani, string Recete)> gecmis = new()
        {
            (21, 0, 1, "Üst solunum yolu enfeksiyonu", "Bol sıvı ve istirahat"),
            (18, 2, 0, "Hipertansiyon", "Tansiyon takibi, tuzsuz beslenme"),
            (14, 3, 2, "Göz kuruluğu", "Suni gözyaşı, günde 4 kez"),
            (12, 1, 1, "Demir eksikliği", "Demir takviyesi, 3 ay sonra kontrol"),
            (9, 4, 4, "Ayak bileği burkulması", "Buz uygulaması ve bandaj"),
            (7, 2, 0, "Hipertansiyon kontrolü", "Aynı tedaviye devam"),
            (5, 0, 3, "Bademcik iltihabı", "Ağız gargarası, kontrol 1 hafta sonra"),
            (3, 3, 1, "Gastrit", "Baharatlı ve asitli gıdalardan kaçınma"),
            (2, 2, 0, "Ritim bozukluğu şüphesi", "EKG istendi")
        };

        List<Randevu> randevular = new List<Randevu>();
        foreach (var kayit in gecmis)
        {
            DateTime tarih = DateTime.Today.AddDays(-kayit.Gun).AddHours(11);
            Randevu randevu = RandevuOlustur(hastalar[kayit.Hasta], doktorlar[kayit.Doktor], tarih);
            randevu.Durum = RandevuDurumu.Tamamlandi;
            randevu.Muayene = new Muayene { Tani = kayit.Tani, Recete = kayit.Recete, KayitTarihi = tarih };
            randevular.Add(randevu);
        }
        return randevular;
    }

    private static Randevu RandevuOlustur(Hasta hasta, Doktor doktor, DateTime tarihSaat)
    {
        return new Randevu { Hasta = hasta, Doktor = doktor, TarihSaat = tarihSaat };
    }

    private static OnDegerlendirme DegerlendirmeOlustur(Hasta hasta, string sikayet, Aciliyet aciliyet, Bolum? bolum, int kacGunOnce)
    {
        return new OnDegerlendirme
        {
            Hasta = hasta,
            Sikayet = sikayet,
            Aciliyet = aciliyet,
            OnerilenBolum = bolum,
            Aciklama = "Sunum için eklenmiş örnek kayıt.",
            Kaynak = "Örnek veri",
            Tarih = DateTime.Today.AddDays(-kacGunOnce).AddHours(10)
        };
    }

    private static Doktor DoktorOlustur(
        string ad, string soyad, string kullaniciAdi, string bolumAdi, Dictionary<string, Bolum> bolumler, string sifre)
    {
        Doktor doktor = new Doktor
        {
            Ad = ad,
            Soyad = soyad,
            KullaniciAdi = kullaniciAdi,
            SifreHash = SifreIslemleri.Hashle(sifre),
            // Yönetici bölümün adını değiştirmişse ilk bölüm kullanılır.
            Bolum = bolumler.GetValueOrDefault(bolumAdi) ?? bolumler.Values.First()
        };

        for (DayOfWeek gun = DayOfWeek.Monday; gun <= DayOfWeek.Saturday; gun++)
            doktor.CalismaSaatleri.Add(new CalismaSaati { Gun = gun, Baslangic = new TimeOnly(9, 0), Bitis = new TimeOnly(17, 0) });

        return doktor;
    }

    private static Hasta HastaOlustur(string tc, string ad, string soyad, DateOnly dogumTarihi, Cinsiyet cinsiyet, string sifre)
    {
        return new Hasta
        {
            TcKimlikNo = tc,
            KullaniciAdi = tc,
            Ad = ad,
            Soyad = soyad,
            DogumTarihi = dogumTarihi,
            Cinsiyet = cinsiyet,
            SifreHash = SifreIslemleri.Hashle(sifre)
        };
    }
}
