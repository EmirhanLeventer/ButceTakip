using ButceTakip.Core;
using ButceTakip.Data;

namespace ButceTakip.Tests;

public class HesapServisiTests : IDisposable
{
    // Hazır hesap: 1 Nakit
    private readonly TestVeritabani _test = new();
    private readonly HesapRepository _hesaplar;
    private readonly HesapServisi _servis;

    public HesapServisiTests()
    {
        _hesaplar = new HesapRepository(_test.Db);
        _servis = new HesapServisi(_hesaplar, new IslemRepository(_test.Db));
    }

    public void Dispose() => _test.Dispose();

    [Fact]
    public void Ekle_YeniAd_Kaydeder()
    {
        _servis.Ekle(new Hesap("Banka", 1500));

        Assert.Equal(1500, _hesaplar.Listele().Single(h => h.Ad == "Banka").BaslangicBakiyesi);
    }

    [Fact]
    public void Ekle_AyniAd_HataVerir()
    {
        Assert.Throws<ArgumentException>(() => _servis.Ekle(new Hesap("NAKİT", 0)));
        Assert.Single(_hesaplar.Listele());
    }

    [Fact]
    public void Guncelle_BaslangicBakiyesiDegisir_GuncelBakiyeDeDegisir()
    {
        _test.Db.Islemler.Add(new Gider(200, "Market", new DateTime(2026, 12, 1)) { KategoriId = 3, HesapId = 1 });
        _test.Db.SaveChanges();

        Hesap nakit = _hesaplar.Getir(1)!;
        nakit.BaslangicBakiyesi = 1000;
        _servis.Guncelle(nakit);
        _test.Db.ChangeTracker.Clear();

        Assert.Equal(800, _hesaplar.Listele().Single().GuncelBakiye());
    }

    [Fact]
    public void Guncelle_BaskaHesabinAdi_HataVerir()
    {
        _servis.Ekle(new Hesap("Banka", 0));
        Hesap nakit = _hesaplar.Getir(1)!;
        nakit.Ad = "banka";

        Assert.Throws<ArgumentException>(() => _servis.Guncelle(nakit));
    }

    [Fact]
    public void Sil_IslemiYoksa_Siler()
    {
        _servis.Sil(1);

        Assert.Empty(_hesaplar.Listele());
    }

    [Fact]
    public void Sil_IslemiVarsa_HataVerir()
    {
        _test.Db.Islemler.Add(new Gelir(100, "Burs", new DateTime(2026, 12, 1)) { KategoriId = 2, HesapId = 1 });
        _test.Db.SaveChanges();

        Assert.Throws<ArgumentException>(() => _servis.Sil(1));
        Assert.Single(_hesaplar.Listele());
    }
}
