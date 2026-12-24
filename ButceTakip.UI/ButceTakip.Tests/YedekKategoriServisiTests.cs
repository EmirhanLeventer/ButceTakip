using ButceTakip.Core;

namespace ButceTakip.Tests;

public class YedekKategoriServisiTests
{
    private readonly IYapayZekaServisi _servis = new YedekKategoriServisi();

    private readonly List<Kategori> _kategoriler =
    [
        new("Maaş", KategoriTuru.Gelir),
        new("Burs", KategoriTuru.Gelir),
        new("Market", KategoriTuru.Gider),
        new("Kira", KategoriTuru.Gider),
        new("Fatura", KategoriTuru.Gider),
        new("Ulaşım", KategoriTuru.Gider),
        new("Eğlence", KategoriTuru.Gider),
        new("Diğer", KategoriTuru.Gider)
    ];

    [Theory]
    [InlineData("Aralık maaşı", "Maaş")]
    [InlineData("KYK ödemesi", "Burs")]
    [InlineData("Migros alışverişi", "Market")]
    [InlineData("Ev kirası", "Kira")]
    [InlineData("Elektrik", "Fatura")]
    [InlineData("Otobüs bileti", "Ulaşım")]
    [InlineData("Sinema", "Eğlence")]
    public async Task AnahtarKelimedenKategoriBulur(string aciklama, string beklenen)
    {
        Kategori? oneri = await _servis.KategoriOnerAsync(aciklama, _kategoriler);

        Assert.Equal(beklenen, oneri?.Ad);
    }

    [Theory]
    [InlineData("MİGROS")]
    [InlineData("MIGROS")]
    [InlineData("ŞOK-1234")]
    [InlineData("sok")]
    public async Task BuyukHarfVeTurkceHarfFarkEtmez(string aciklama)
    {
        Kategori? oneri = await _servis.KategoriOnerAsync(aciklama, _kategoriler);

        Assert.Equal("Market", oneri?.Ad);
    }

    [Fact]
    public async Task KullanicininEkledigiKategoriyiAdindanBulur()
    {
        _kategoriler.Add(new Kategori("Evcil Hayvan", KategoriTuru.Gider));

        Kategori? oneri = await _servis.KategoriOnerAsync("evcil hayvan maması", _kategoriler);

        Assert.Equal("Evcil Hayvan", oneri?.Ad);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Hediye")]
    [InlineData("Kiraz")] // "kira" ile başlıyor ama kira değil
    public async Task TanimadigiAciklamadaOneriVermez(string aciklama)
    {
        Assert.Null(await _servis.KategoriOnerAsync(aciklama, _kategoriler));
    }

    [Fact]
    public async Task ListedeOlmayanKategoriyiOnermez()
    {
        List<Kategori> gelirler = _kategoriler.Where(k => k.Tur == KategoriTuru.Gelir).ToList();

        Assert.Null(await _servis.KategoriOnerAsync("Migros", gelirler));
    }
}
