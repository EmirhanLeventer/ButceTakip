using ButceTakip.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ButceTakip.Tests;

// Her test için bellekte boş bir veritabanı açar, gerçek butce.db'ye dokunmaz
public class TestVeritabani : IDisposable
{
    private readonly SqliteConnection _baglanti = new("Data Source=:memory:");

    public ButceDbContext Db { get; }

    public TestVeritabani()
    {
        // Bağlantı açık kaldığı sürece bellekteki veritabanı silinmez
        _baglanti.Open();

        var ayarlar = new DbContextOptionsBuilder<ButceDbContext>()
            .UseSqlite(_baglanti)
            .Options;

        Db = new ButceDbContext(ayarlar);
        Db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Db.Dispose();
        _baglanti.Dispose();
    }
}
