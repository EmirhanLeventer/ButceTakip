using ButceTakip.Core;
using ButceTakip.Data;

namespace ButceTakip.Tests;

public class IslemServisiTests : IDisposable
{
    // Hazır gelen kayıtların numaraları
    private const int Maas = 1;
    private const int Market = 3;
    private const int Ulasim = 6;
    private const int Nakit = 1;
    private const int OlmayanKayit = 999;

    private readonly TestVeritabani _test = new();
    private readonly IslemRepository _islemler;
    private readonly IslemServisi _servis;

    public IslemServisiTests()
    {
        _islemler = new IslemRepository(_test.Db);
        _servis = new IslemServisi(
            _islemler,
            new Repository<Kategori>(_test.Db),
            new Repository<Hesap>(_test.Db));
    }

    public void Dispose() => _test.Dispose();

    private static Gelir YeniGelir(int kategoriId, int hesapId = Nakit) =>
        new(20000m, "Maaş", new DateTime(2026, 12, 1)) { KategoriId = kategoriId, HesapId = hesapId };

    private static Gider YeniGider(int kategoriId, int hesapId = Nakit) =>
        new(450m, "Migros", new DateTime(2026, 12, 5)) { KategoriId = kategoriId, HesapId = hesapId };

    [Fact]
    public void UygunGelirVeGiderKaydedilir()
    {
        _servis.Ekle(YeniGelir(Maas));
        _servis.Ekle(YeniGider(Market));

        Assert.Equal(2, _islemler.Listele().Count);
    }

    [Fact]
    public void GiderGelirKategorisineEklenemez()
    {
        var hata = Assert.Throws<ArgumentException>(() => _servis.Ekle(YeniGider(Maas)));

        Assert.Contains("Maaş", hata.Message);
        Assert.Empty(_islemler.Listele());
    }

    [Fact]
    public void GelirGiderKategorisineEklenemez()
    {
        var hata = Assert.Throws<ArgumentException>(() => _servis.Ekle(YeniGelir(Market)));

        Assert.Contains("Market", hata.Message);
        Assert.Empty(_islemler.Listele());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(OlmayanKayit)]
    public void KategoriYoksaEklenemez(int kategoriId)
    {
        var hata = Assert.Throws<ArgumentException>(() => _servis.Ekle(YeniGider(kategoriId)));

        Assert.Contains("kategori seçin", hata.Message);
        Assert.Empty(_islemler.Listele());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(OlmayanKayit)]
    public void HesapYoksaEklenemez(int hesapId)
    {
        var hata = Assert.Throws<ArgumentException>(() => _servis.Ekle(YeniGider(Market, hesapId)));

        Assert.Contains("hesap seçin", hata.Message);
        Assert.Empty(_islemler.Listele());
    }

    [Fact]
    public void Guncelle_UygunDegisikligiKaydeder()
    {
        Gider gider = YeniGider(Market);
        _servis.Ekle(gider);

        gider.KategoriId = Ulasim;
        gider.Tutar = 60m;
        _servis.Guncelle(gider);
        _test.Db.ChangeTracker.Clear();

        Islem kayit = Assert.Single(_islemler.Listele());
        Assert.Equal("Ulaşım", kayit.Kategori?.Ad);
        Assert.Equal(60m, kayit.Tutar);
    }

    [Fact]
    public void Guncelle_YanlisTurdeKategoriyiKaydetmez()
    {
        Gider gider = YeniGider(Market);
        _servis.Ekle(gider);

        gider.KategoriId = Maas;
        Assert.Throws<ArgumentException>(() => _servis.Guncelle(gider));
        _test.Db.ChangeTracker.Clear();

        Assert.Equal(Market, Assert.Single(_islemler.Listele()).KategoriId);
    }

    // Yıl kutusuna yanlışlıkla 0026 yazılırsa veya tarih boş kalırsa
    [Theory]
    [InlineData(1)]
    [InlineData(26)]
    [InlineData(1999)]
    [InlineData(2101)]
    public void YiliYanlisIslemKaydedilmez(int yil)
    {
        Gider gider = YeniGider(Market);
        gider.Tarih = new DateTime(yil, 1, 1);

        var hata = Assert.Throws<ArgumentException>(() => _servis.Ekle(gider));

        Assert.Contains("tarih", hata.Message);
        Assert.Empty(_islemler.Listele());
    }
}
