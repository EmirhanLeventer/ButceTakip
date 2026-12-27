using ButceTakip.Core;
using ButceTakip.Data;

namespace ButceTakip.Tests;

public class OzetServisiTests : IDisposable
{
    // Hazır gelen kayıtların numaraları
    private const int Maas = 1;
    private const int Market = 3;
    private const int Ulasim = 6;
    private const int Nakit = 1;

    private readonly TestVeritabani _test = new();
    private readonly IslemRepository _islemler;
    private readonly OzetServisi _servis;

    public OzetServisiTests()
    {
        _islemler = new IslemRepository(_test.Db);
        _servis = new OzetServisi(_islemler);
    }

    public void Dispose() => _test.Dispose();

    private void GelirEkle(decimal tutar, DateTime tarih) =>
        _islemler.Ekle(new Gelir(tutar, "Maaş", tarih) { KategoriId = Maas, HesapId = Nakit });

    private void GiderEkle(decimal tutar, int kategoriId, DateTime tarih) =>
        _islemler.Ekle(new Gider(tutar, "Harcama", tarih) { KategoriId = kategoriId, HesapId = Nakit });

    [Fact]
    public void AyinIslemleri_SadeceOAyiKategoriVeHesaplaGetirir()
    {
        GelirEkle(20000m, new DateTime(2026, 12, 1));
        GiderEkle(150m, Market, new DateTime(2026, 12, 31, 23, 59, 0));
        GiderEkle(300m, Market, new DateTime(2026, 11, 30));
        GiderEkle(400m, Market, new DateTime(2025, 12, 10));

        List<Islem> islemler = _servis.AyinIslemleri(2026, 12);

        Assert.Equal(new[] { 150m, 20000m }, islemler.Select(i => i.Tutar));
        Assert.All(islemler, i => Assert.True(i.Kategori != null && i.Hesap != null));
    }

    [Fact]
    public void AyinIslemleri_IslemYoksaBosListeDoner() =>
        Assert.Empty(_servis.AyinIslemleri(2026, 12));

    [Fact]
    public void AylikOzet_GelirVeGideriAyriToplar()
    {
        GelirEkle(20000m, new DateTime(2026, 12, 1));
        GiderEkle(450.10m, Market, new DateTime(2026, 12, 5));
        GiderEkle(49.90m, Ulasim, new DateTime(2026, 12, 6));

        AylikOzet ozet = _servis.AylikOzetGetir(2026, 12);

        Assert.Equal(20000m, ozet.ToplamGelir);
        Assert.Equal(500m, ozet.ToplamGider);
        Assert.Equal(19500m, ozet.Net);
    }

    [Fact]
    public void AylikOzet_BaskaAyVeYiliSaymaz()
    {
        GiderEkle(100m, Market, new DateTime(2026, 11, 30, 23, 59, 0));
        GiderEkle(200m, Market, new DateTime(2026, 12, 31, 23, 59, 0));
        GiderEkle(300m, Market, new DateTime(2025, 12, 10));

        Assert.Equal(200m, _servis.AylikOzetGetir(2026, 12).ToplamGider);
    }

    [Fact]
    public void AylikOzet_IslemYoksaSifirDoner()
    {
        AylikOzet ozet = _servis.AylikOzetGetir(2026, 12);

        Assert.Equal(0m, ozet.ToplamGelir);
        Assert.Equal(0m, ozet.ToplamGider);
        Assert.Equal(0m, ozet.Net);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void AylikOzet_GecersizAydaHataVerir(int ay)
    {
        Assert.Throws<ArgumentException>(() => _servis.AylikOzetGetir(2026, ay));
    }

    [Fact]
    public void KategoriyeGoreHarcama_ToplarVeCoktanAzaSiralar()
    {
        GelirEkle(20000m, new DateTime(2026, 12, 1));
        GiderEkle(150m, Ulasim, new DateTime(2026, 12, 2));
        GiderEkle(300m, Market, new DateTime(2026, 12, 3));
        GiderEkle(200m, Market, new DateTime(2026, 12, 4));

        List<KategoriHarcama> sonuc = _servis.KategoriyeGoreHarcama(2026, 12);

        Assert.Equal(2, sonuc.Count);
        Assert.Equal("Market", sonuc[0].KategoriAdi);
        Assert.Equal(500m, sonuc[0].Toplam);
        Assert.Equal("Ulaşım", sonuc[1].KategoriAdi);
        Assert.Equal(150m, sonuc[1].Toplam);
    }

    [Fact]
    public void SonAylariGetir_EskidenYeniyeSiralarVeYilDegisiminiBilir()
    {
        GelirEkle(1000m, new DateTime(2025, 12, 5));
        GiderEkle(300m, Market, new DateTime(2026, 1, 10));
        GiderEkle(50m, Market, new DateTime(2025, 10, 31));

        List<AylikOzet> sonuc = _servis.SonAylariGetir(2026, 1, 3);

        Assert.Equal(new[] { (2025, 11), (2025, 12), (2026, 1) }, sonuc.Select(o => (o.Yil, o.Ay)));
        Assert.Equal(1000m, sonuc[1].ToplamGelir);
        Assert.Equal(300m, sonuc[2].ToplamGider);
    }

    [Fact]
    public void SonAylariGetir_IslemsizAyiSifirlaGosterir()
    {
        GiderEkle(100m, Market, new DateTime(2026, 12, 1));

        List<AylikOzet> sonuc = _servis.SonAylariGetir(2026, 12, 6);

        Assert.Equal(6, sonuc.Count);
        Assert.Equal(0m, sonuc[0].ToplamGider);
        Assert.Equal(100m, sonuc[5].ToplamGider);
    }
}
