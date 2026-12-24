using ButceTakip.Core;
using ButceTakip.Data;

namespace ButceTakip.Tests;

// İnternet gerekmesin diye analizi YedekKategoriServisi yazar
public class AnalizServisiTests : IDisposable
{
    private const int Maas = 1;
    private const int Market = 3;
    private const int Ulasim = 6;
    private const int Nakit = 1;

    private readonly TestVeritabani _test = new();
    private readonly IslemRepository _islemler;
    private readonly ButceRepository _butceler;
    private readonly Repository<AiAnaliz> _analizler;
    private readonly AnalizServisi _servis;

    public AnalizServisiTests()
    {
        _islemler = new IslemRepository(_test.Db);
        _butceler = new ButceRepository(_test.Db);
        _analizler = new Repository<AiAnaliz>(_test.Db);

        OzetServisi ozet = new(_islemler);
        _servis = new AnalizServisi(
            _analizler, ozet, new ButceServisi(_butceler, ozet), new YedekKategoriServisi());
    }

    public void Dispose() => _test.Dispose();

    private void GelirEkle(decimal tutar) =>
        _islemler.Ekle(new Gelir(tutar, "Maaş", new DateTime(2026, 12, 1)) { KategoriId = Maas, HesapId = Nakit });

    private void GiderEkle(decimal tutar, int kategoriId) =>
        _islemler.Ekle(new Gider(tutar, "Harcama", new DateTime(2026, 12, 5)) { KategoriId = kategoriId, HesapId = Nakit });

    [Fact]
    public async Task AnaliziYazarVeVeritabaninaKaydeder()
    {
        GelirEkle(5000m);
        GiderEkle(1200m, Market);
        GiderEkle(300m, Ulasim);
        _butceler.Ekle(new Butce(Market, 2026, 12, 1000m));
        _butceler.Ekle(new Butce(Ulasim, 2026, 12, 500m));

        await _servis.OlusturAsync(2026, 12);
        _test.Db.ChangeTracker.Clear();

        AiAnaliz kayit = Assert.Single(_analizler.Listele());
        Assert.Equal("Yedek", kayit.Kaynak);
        Assert.Equal((2026, 12), (kayit.Yil, kayit.Ay));
        Assert.NotEqual(default, kayit.Tarih);
        Assert.Equal(
            "Bu ay 5.000,00 TL gelir, 1.500,00 TL gider var. Elinde 3.500,00 TL kaldı. " +
            "En çok harcama Market kategorisinde: 1.200,00 TL. Market bütçesi 200,00 TL aşıldı.",
            kayit.Metin);
    }

    [Fact]
    public async Task GiderGelirdenFazlaysaBunuYazar()
    {
        GelirEkle(1000m);
        GiderEkle(1250m, Market);

        AiAnaliz analiz = await _servis.OlusturAsync(2026, 12);

        Assert.Contains("Gelirinden 250,00 TL fazla harcadın.", analiz.Metin);
    }

    [Fact]
    public async Task HicGiderYoksaDaCalisir()
    {
        GelirEkle(1000m);

        AiAnaliz analiz = await _servis.OlusturAsync(2026, 12);

        Assert.DoesNotContain("En çok harcama", analiz.Metin);
    }

    [Fact]
    public async Task IslemOlmayanAydaHataVerirVeKaydetmez()
    {
        GelirEkle(1000m);

        await Assert.ThrowsAsync<ArgumentException>(() => _servis.OlusturAsync(2026, 11));

        Assert.Empty(_analizler.Listele());
    }

    [Fact]
    public async Task SonAnalizGetir_AyinEnYeniAnaliziniDondurur()
    {
        GelirEkle(1000m);
        await _servis.OlusturAsync(2026, 12);
        GiderEkle(400m, Market);
        AiAnaliz ikinci = await _servis.OlusturAsync(2026, 12);

        Assert.Equal(ikinci.Id, _servis.SonAnalizGetir(2026, 12)?.Id);
        Assert.Null(_servis.SonAnalizGetir(2026, 11));
    }

    [Fact]
    public void BosMetinVeGecersizAyKabulEdilmez()
    {
        Assert.Throws<ArgumentException>(() => new AiAnaliz(2026, 12, " ", "Gemini"));
        Assert.Throws<ArgumentException>(() => new AiAnaliz(2026, 13, "Metin", "Gemini"));
    }
}
