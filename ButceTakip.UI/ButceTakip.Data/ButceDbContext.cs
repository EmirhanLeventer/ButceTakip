using System;
using System.Collections.Generic;
using System.Text;
using ButceTakip.Core;
using Microsoft.EntityFrameworkCore;

namespace ButceTakip.Data;

public class ButceDbContext : DbContext
{
    public DbSet<Islem> Islemler => Set<Islem>();
    public DbSet<Gelir> Gelirler => Set<Gelir>();
    public DbSet<Gider> Giderler => Set<Gider>();
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Hesap> Hesaplar => Set<Hesap>();
    public DbSet<Butce> Butceler => Set<Butce>();
    public DbSet<AiAnaliz> AiAnalizler => Set<AiAnaliz>();

    public ButceDbContext()
    {
    }

    // Testler kendi geçici veritabanını buradan verir
    public ButceDbContext(DbContextOptions<ButceDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        // Ayar dışarıdan verildiyse gerçek veritabanına bağlanma
        if (options.IsConfigured)
            return;

        string klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ButceTakip");
        Directory.CreateDirectory(klasor);

        options.UseSqlite($"Data Source={Path.Combine(klasor, "butce.db")}");
    }
    protected override void OnModelCreating(ModelBuilder model)
    {
        // Gelir ve Gider aynı tabloda durur, IslemTuru sütunu ayırır
        model.Entity<Islem>()
            .HasDiscriminator<string>("IslemTuru")
            .HasValue<Gelir>("Gelir")
            .HasValue<Gider>("Gider");

        // İşlemi olan kategori veya hesap silinemez
        model.Entity<Islem>()
            .HasOne(i => i.Kategori).WithMany()
            .HasForeignKey(i => i.KategoriId)
            .OnDelete(DeleteBehavior.Restrict);

        model.Entity<Islem>()
            .HasOne(i => i.Hesap).WithMany(h => h.Islemler)
            .HasForeignKey(i => i.HesapId)
            .OnDelete(DeleteBehavior.Restrict);

        // Bir kategoriye aynı ay için tek bütçe
        model.Entity<Butce>()
            .HasIndex(b => new { b.KategoriId, b.Yil, b.Ay })
            .IsUnique();

        // Hazır gelen kayıtlar
        model.Entity<Kategori>().HasData(
            new Kategori("Maaş", KategoriTuru.Gelir) { Id = 1 },
            new Kategori("Burs", KategoriTuru.Gelir) { Id = 2 },
            new Kategori("Market", KategoriTuru.Gider) { Id = 3 },
            new Kategori("Kira", KategoriTuru.Gider) { Id = 4 },
            new Kategori("Fatura", KategoriTuru.Gider) { Id = 5 },
            new Kategori("Ulaşım", KategoriTuru.Gider) { Id = 6 },
            new Kategori("Eğlence", KategoriTuru.Gider) { Id = 7 },
            new Kategori("Diğer", KategoriTuru.Gider) { Id = 8 });

        model.Entity<Hesap>().HasData(new Hesap("Nakit", 0) { Id = 1 });
    }
}
