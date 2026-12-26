using ButceTakip.Core;
using ButceTakip.Data;
using Microsoft.EntityFrameworkCore;

namespace ButceTakip.Tests;

public class ButceServisiTests : IDisposable
{
    // Hazır gelen kayıtların numaraları
    private const int Market = 3;
    private const int Ulasim = 6;
    private const int Nakit = 1;

    private readonly TestVeritabani _test = new();
    private readonly IslemRepository _islemler;
    private readonly ButceRepository _butceler;
    private readonly ButceServisi _servis;

    public ButceServisiTests()
    {
        _islemler = new IslemRepository(_test.Db);
        _butceler = new ButceRepository(_test.Db);
        _servis = new ButceServisi(_butceler, new OzetServisi(_islemler));
    }

    public void Dispose() => _test.Dispose();

    private void GiderEkle(decimal tutar, int kategoriId, DateTime tarih) =>
        _islemler.Ekle(new Gider(tutar, "Harcama", tarih) { KategoriId = kategoriId, HesapId = Nakit });

    [Fact]
    public void LimitAsilinca_AsildiVeKalanEksiOlur()
    {
        _butceler.Ekle(new Butce(Market, 2026, 12, 1000m));
        GiderEkle(700m, Market, new DateTime(2026, 12, 5));
        GiderEkle(500m, Market, new DateTime(2026, 12, 10));

        ButceDurumu durum = Assert.Single(_servis.DurumlariGetir(2026, 12));

        Assert.True(durum.Asildi);
        Assert.Equal("Market", durum.KategoriAdi);
        Assert.Equal(Market, durum.KategoriId);
        Assert.Equal(_butceler.Listele()[0].Id, durum.ButceId);
        Assert.Equal(1200m, durum.Harcanan);
        Assert.Equal(-200m, durum.Kalan);
        Assert.Equal(120m, durum.KullanimYuzdesi);
    }

    [Theory]
    [InlineData(999.99, false)]
    [InlineData(1000, false)]
    [InlineData(1000.01, true)]
    public void TamLimitteAsilmisSayilmaz(double harcanan, bool beklenen)
    {
        _butceler.Ekle(new Butce(Market, 2026, 12, 1000m));
        GiderEkle((decimal)harcanan, Market, new DateTime(2026, 12, 5));

        Assert.Equal(beklenen, _servis.DurumlariGetir(2026, 12)[0].Asildi);
    }

    [Fact]
    public void HarcamaYoksa_LimitinTamamiKalir()
    {
        _butceler.Ekle(new Butce(Market, 2026, 12, 1000m));

        ButceDurumu durum = Assert.Single(_servis.DurumlariGetir(2026, 12));

        Assert.False(durum.Asildi);
        Assert.Equal(1000m, durum.Kalan);
        Assert.Equal(0m, durum.KullanimYuzdesi);
    }

    [Fact]
    public void BaskaAyVeBaskaKategoriHarcamasiSayilmaz()
    {
        _butceler.Ekle(new Butce(Market, 2026, 12, 1000m));
        _butceler.Ekle(new Butce(Market, 2026, 11, 50m));
        GiderEkle(5000m, Market, new DateTime(2026, 11, 30));
        GiderEkle(5000m, Ulasim, new DateTime(2026, 12, 5));

        ButceDurumu durum = Assert.Single(_servis.DurumlariGetir(2026, 12));

        Assert.Equal(1000m, durum.Limit);
        Assert.Equal(0m, durum.Harcanan);
    }

    [Fact]
    public void AsilanlariGetir_SadeceAsilanlariDondurur()
    {
        _butceler.Ekle(new Butce(Market, 2026, 12, 1000m));
        _butceler.Ekle(new Butce(Ulasim, 2026, 12, 300m));
        GiderEkle(900m, Market, new DateTime(2026, 12, 5));
        GiderEkle(450m, Ulasim, new DateTime(2026, 12, 6));

        Assert.Equal("Ulaşım", _servis.DurumlariGetir(2026, 12)[0].KategoriAdi);
        Assert.Equal("Ulaşım", Assert.Single(_servis.AsilanlariGetir(2026, 12)).KategoriAdi);
    }

    [Fact]
    public void ButceRepository_KategoriAdiniDaGetirir()
    {
        _butceler.Ekle(new Butce(Market, 2026, 12, 1000m));
        _test.Db.ChangeTracker.Clear();

        Assert.Equal("Market", Assert.Single(_butceler.Listele()).Kategori?.Ad);
    }

    [Fact]
    public void AyniKategoriyeAyniAyIkinciButceEklenemez()
    {
        _butceler.Ekle(new Butce(Market, 2026, 12, 1000m));

        Assert.Throws<DbUpdateException>(() => _butceler.Ekle(new Butce(Market, 2026, 12, 2000m)));
    }
}
