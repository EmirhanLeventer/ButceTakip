using ButceTakip.Core;
using ButceTakip.Data;

namespace ButceTakip.Tests;

public class ButceKayitServisiTests : IDisposable
{
    // Hazır gelen kategorilerin numaraları
    private const int Maas = 1;
    private const int Market = 3;
    private const int Ulasim = 6;

    private readonly TestVeritabani _test = new();
    private readonly ButceRepository _butceler;
    private readonly ButceKayitServisi _servis;

    public ButceKayitServisiTests()
    {
        _butceler = new ButceRepository(_test.Db);
        _servis = new ButceKayitServisi(_butceler, new Repository<Kategori>(_test.Db));
    }

    public void Dispose() => _test.Dispose();

    [Fact]
    public void GecerliButceKaydedilir()
    {
        _servis.Ekle(new Butce(Market, 2026, 12, 1500m));

        Assert.Equal(1500m, Assert.Single(_butceler.Listele()).Limit);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(999)]
    public void KategoriSecilmezse_HataVerir(int kategoriId)
    {
        var hata = Assert.Throws<ArgumentException>(() => _servis.Ekle(new Butce(kategoriId, 2026, 12, 1500m)));

        Assert.Equal("Lütfen bir kategori seçin.", hata.Message);
        Assert.Empty(_butceler.Listele());
    }

    [Fact]
    public void GelirKategorisineButceKonamaz()
    {
        Assert.Throws<ArgumentException>(() => _servis.Ekle(new Butce(Maas, 2026, 12, 1500m)));

        Assert.Empty(_butceler.Listele());
    }

    [Fact]
    public void AyniKategoriyeAyniAyIkinciButceKonamaz()
    {
        _servis.Ekle(new Butce(Market, 2026, 12, 1500m));

        var hata = Assert.Throws<ArgumentException>(() => _servis.Ekle(new Butce(Market, 2026, 12, 2000m)));

        Assert.Contains("Market", hata.Message);
        Assert.Single(_butceler.Listele());
    }

    [Fact]
    public void BaskaAyaVeyaBaskaKategoriyeButceKonabilir()
    {
        _servis.Ekle(new Butce(Market, 2026, 12, 1500m));
        _servis.Ekle(new Butce(Market, 2027, 1, 1500m));
        _servis.Ekle(new Butce(Ulasim, 2026, 12, 500m));

        Assert.Equal(3, _butceler.Listele().Count);
    }

    [Fact]
    public void LimitDegistirilebilir()
    {
        _servis.Ekle(new Butce(Market, 2026, 12, 1500m));

        Butce butce = _butceler.Listele()[0];
        butce.Limit = 1800m;
        _servis.Guncelle(butce);
        _test.Db.ChangeTracker.Clear();

        Assert.Equal(1800m, Assert.Single(_butceler.Listele()).Limit);
    }
}
