using KlinikRandevu.Entities;
using Microsoft.EntityFrameworkCore;

namespace KlinikRandevu.DataAccess;

/// <summary>Programın veritabanıyla konuşan sınıfı. Her DbSet bir tabloya karşılık gelir.</summary>
public class KlinikDbContext : DbContext
{
    private readonly string _baglantiCumlesi;

    public KlinikDbContext(string baglantiCumlesi)
    {
        _baglantiCumlesi = baglantiCumlesi;
    }

    public DbSet<Kisi> Kisiler { get; set; }
    public DbSet<Hasta> Hastalar { get; set; }
    public DbSet<Doktor> Doktorlar { get; set; }
    public DbSet<Sekreter> Sekreterler { get; set; }
    public DbSet<Yonetici> Yoneticiler { get; set; }
    public DbSet<Bolum> Bolumler { get; set; }
    public DbSet<CalismaSaati> CalismaSaatleri { get; set; }
    public DbSet<OnDegerlendirme> OnDegerlendirmeler { get; set; }
    public DbSet<Randevu> Randevular { get; set; }
    public DbSet<Muayene> Muayeneler { get; set; }

    /// <summary>Veritabanı veya eksik tablolar varsa oluşturur, varsa dokunmaz.</summary>
    public void TablolariHazirla()
    {
        Database.Migrate();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder ayarlar)
    {
        ayarlar.UseNpgsql(_baglantiCumlesi);
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        // Ortak bilgiler Kullanicilar tablosunda, hastaya ve doktora özel olanlar kendi tablolarında durur.
        model.Entity<Kisi>().ToTable("Kullanicilar");
        model.Entity<Hasta>().ToTable("Hastalar", tablo => tablo.Property(h => h.Id).HasColumnName("KullaniciId"));
        model.Entity<Doktor>().ToTable("Doktorlar", tablo => tablo.Property(d => d.Id).HasColumnName("KullaniciId"));

        model.Entity<Sekreter>().ToTable("Sekreterler", tablo => tablo.Property(s => s.Id).HasColumnName("KullaniciId"));
        model.Entity<Yonetici>().ToTable("Yoneticiler", tablo => tablo.Property(y => y.Id).HasColumnName("KullaniciId"));

        model.Entity<Kisi>().Property(k => k.Ad).HasMaxLength(50);
        model.Entity<Kisi>().Property(k => k.Soyad).HasMaxLength(50);

        model.Entity<Kisi>().Property(k => k.KullaniciAdi).HasMaxLength(50);
        model.Entity<Kisi>().HasIndex(k => k.KullaniciAdi).IsUnique();
        model.Entity<Kisi>().Property(k => k.SifreHash).HasMaxLength(200);

        model.Entity<Hasta>().Property(h => h.TcKimlikNo).HasMaxLength(11);
        model.Entity<Hasta>().HasIndex(h => h.TcKimlikNo).IsUnique();
        model.Entity<Hasta>().Property(h => h.Telefon).HasMaxLength(20);

        // İçinde doktor olan bölüm silinemez.
        model.Entity<Doktor>().HasOne(d => d.Bolum).WithMany().HasForeignKey(d => d.BolumId)
            .OnDelete(DeleteBehavior.Restrict);

        // Bir doktorun birden çok çalışma günü olur. Doktor silinirse saatleri de silinir.
        model.Entity<Doktor>().HasMany(d => d.CalismaSaatleri).WithOne().HasForeignKey(c => c.DoktorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Randevusu olan hasta veya doktor silinemez, geçmiş kayıtlar korunur.
        model.Entity<Randevu>().HasOne(r => r.Hasta).WithMany().HasForeignKey(r => r.HastaId)
            .OnDelete(DeleteBehavior.Restrict);
        model.Entity<Randevu>().HasOne(r => r.Doktor).WithMany().HasForeignKey(r => r.DoktorId)
            .OnDelete(DeleteBehavior.Restrict);
        model.Entity<Randevu>().Property(r => r.TarihSaat).HasColumnType("timestamp without time zone");

        // Bir doktorun aynı saatte iki randevusu olamaz. İptal edilenler (3) sayılmaz, o saat yeniden verilebilir.
        model.Entity<Randevu>().HasIndex(r => new { r.DoktorId, r.TarihSaat }).IsUnique()
            .HasFilter("\"Durum\" <> 3");

        model.Entity<OnDegerlendirme>().HasOne(o => o.Hasta).WithMany().HasForeignKey(o => o.HastaId)
            .OnDelete(DeleteBehavior.Cascade);
        model.Entity<OnDegerlendirme>().HasOne(o => o.OnerilenBolum).WithMany().HasForeignKey(o => o.OnerilenBolumId)
            .OnDelete(DeleteBehavior.SetNull);
        model.Entity<OnDegerlendirme>().Property(o => o.Sikayet).HasMaxLength(1000);
        model.Entity<OnDegerlendirme>().Property(o => o.Aciklama).HasMaxLength(1000);
        model.Entity<OnDegerlendirme>().Property(o => o.Kaynak).HasMaxLength(50);
        model.Entity<OnDegerlendirme>().Property(o => o.Tarih).HasColumnType("timestamp without time zone");
        model.Entity<Randevu>().HasOne(r => r.OnDegerlendirme).WithMany().HasForeignKey(r => r.OnDegerlendirmeId)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<Muayene>().HasOne<Randevu>().WithOne(r => r.Muayene).HasForeignKey<Muayene>(m => m.RandevuId)
            .OnDelete(DeleteBehavior.Cascade);
        model.Entity<Muayene>().Property(m => m.Tani).HasMaxLength(500);
        model.Entity<Muayene>().Property(m => m.Recete).HasMaxLength(2000);
        model.Entity<Muayene>().Property(m => m.Notlar).HasMaxLength(2000);
        model.Entity<Muayene>().Property(m => m.KayitTarihi).HasColumnType("timestamp without time zone");

        model.Entity<Bolum>().Property(b => b.Ad).HasMaxLength(50);
        model.Entity<Bolum>().HasIndex(b => b.Ad).IsUnique();
        model.Entity<Bolum>().HasData(
            new Bolum { Id = 1, Ad = "Dahiliye" },
            new Bolum { Id = 2, Ad = "Kardiyoloji" },
            new Bolum { Id = 3, Ad = "Göz Hastalıkları" },
            new Bolum { Id = 4, Ad = "Kulak Burun Boğaz" },
            new Bolum { Id = 5, Ad = "Ortopedi" });
    }
}
