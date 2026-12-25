using ButceTakip.Core;
using ButceTakip.Data;

namespace ButceTakip.Tests;

public class KategoriServisiTests : IDisposable
{
    // Hazır kategorilerden: 1 Maaş (gelir), 3 Market, 8 Diğer (gider)
    private readonly TestVeritabani _test = new();
    private readonly Repository<Kategori> _kategoriler;
    private readonly KategoriServisi _servis;

    public KategoriServisiTests()
    {
        _kategoriler = new Repository<Kategori>(_test.Db);
        _servis = new KategoriServisi(
            _kategoriler, new IslemRepository(_test.Db), new ButceRepository(_test.Db));
    }

    public void Dispose() => _test.Dispose();

    [Fact]
    public void Ekle_YeniAd_Kaydeder()
    {
        _servis.Ekle(new Kategori("Sağlık", KategoriTuru.Gider));

        Assert.Contains(_kategoriler.Listele(), k => k.Ad == "Sağlık");
    }

    [Theory]
    [InlineData("Market")]
    [InlineData("MARKET")]
    [InlineData("  market ")]
    [InlineData("DİĞER")]
    public void Ekle_AyniAd_HataVerir(string ad)
    {
        Assert.Throws<ArgumentException>(() => _servis.Ekle(new Kategori(ad, KategoriTuru.Gider)));
        Assert.Equal(8, _kategoriler.Listele().Count);
    }

    [Fact]
    public void Ekle_AyniAdFarkliTur_Kaydeder()
    {
        _servis.Ekle(new Kategori("Diğer", KategoriTuru.Gelir));

        Assert.Equal(2, _kategoriler.Listele().Count(k => k.Ad == "Diğer"));
    }

    [Fact]
    public void Guncelle_KendiAdiylaKaydedilebilir()
    {
        Kategori market = _kategoriler.Getir(3)!;
        market.Ad = "MARKET";
        _servis.Guncelle(market);
        _test.Db.ChangeTracker.Clear();

        Assert.Equal("MARKET", _kategoriler.Getir(3)!.Ad);
    }

    [Fact]
    public void Guncelle_BaskaKategorininAdi_HataVerirVeKaydetmez()
    {
        Kategori market = _kategoriler.Getir(3)!;
        market.Ad = "Kira";

        Assert.Throws<ArgumentException>(() => _servis.Guncelle(market));
        _test.Db.ChangeTracker.Clear();
        Assert.Equal("Market", _kategoriler.Getir(3)!.Ad);
    }

    [Fact]
    public void Sil_KullanilmayanKategori_Siler()
    {
        _servis.Sil(3);

        Assert.Null(_kategoriler.Getir(3));
    }

    [Fact]
    public void Sil_IslemiVarsa_HataVerir()
    {
        _test.Db.Islemler.Add(new Gider(100, "Ekmek", new DateTime(2026, 12, 1)) { KategoriId = 3, HesapId = 1 });
        _test.Db.SaveChanges();

        Assert.Throws<ArgumentException>(() => _servis.Sil(3));
        Assert.NotNull(_kategoriler.Getir(3));
    }

    [Fact]
    public void Sil_ButcesiVarsa_HataVerirVeButceKalir()
    {
        _test.Db.Butceler.Add(new Butce(3, 2026, 12, 1000));
        _test.Db.SaveChanges();

        Assert.Throws<ArgumentException>(() => _servis.Sil(3));
        Assert.Single(_test.Db.Butceler);
    }
}
