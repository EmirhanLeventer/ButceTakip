using ButceTakip.Core;
using ButceTakip.Data;

namespace ButceTakip.Tests;

public class HesapRepositoryTests : IDisposable
{
    private readonly TestVeritabani _test = new();

    public void Dispose() => _test.Dispose();

    [Fact]
    public void Listele_IslemleriYukler_GuncelBakiyeDogruCikar()
    {
        _test.Db.Hesaplar.Add(new Hesap("Banka", 1000) { Id = 2 });
        _test.Db.Islemler.Add(new Gelir(500, "Burs", new DateTime(2026, 12, 1)) { KategoriId = 2, HesapId = 2 });
        _test.Db.Islemler.Add(new Gider(200, "Market", new DateTime(2026, 12, 2)) { KategoriId = 3, HesapId = 2 });
        _test.Db.SaveChanges();

        // Bellekteki kayıtlar silinsin ki işlemler gerçekten veritabanından okunsun
        _test.Db.ChangeTracker.Clear();

        Hesap banka = new HesapRepository(_test.Db).Listele().Single(h => h.Ad == "Banka");

        Assert.Equal(1300, banka.GuncelBakiye());
    }

    [Fact]
    public void Listele_IslemYoksa_BakiyeBaslangicBakiyesidir()
    {
        Hesap nakit = new HesapRepository(_test.Db).Listele().Single();

        Assert.Equal(0, nakit.GuncelBakiye());
    }
}
