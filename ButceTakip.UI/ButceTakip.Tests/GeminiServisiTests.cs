using System.Net;
using System.Text.Json;
using ButceTakip.Core;
using ButceTakip.Data;

namespace ButceTakip.Tests;

// Testler internete çıkmaz, Gemini'nin yerine SahteSunucu cevap verir
public class GeminiServisiTests
{
    private readonly SahteSunucu _sunucu = new();

    private readonly List<Kategori> _kategoriler =
    [
        new("Market", KategoriTuru.Gider),
        new("Ulaşım", KategoriTuru.Gider),
        new("Diğer", KategoriTuru.Gider)
    ];

    private GeminiServisi ServisOlustur(string anahtar = "test-anahtar") =>
        new(new HttpClient(_sunucu), anahtar, new YedekKategoriServisi());

    private static string Cevap(string metin) => JsonSerializer.Serialize(new
    {
        status = "completed",
        steps = new object[]
        {
            new { type = "thought", signature = "" },
            new { type = "model_output", content = new[] { new { type = "text", text = metin } } }
        }
    });

    [Theory]
    [InlineData("Ulaşım")]
    [InlineData(" ulaşım\n")]
    [InlineData("Ulaşım.")]
    [InlineData("**Ulaşım**")]
    public async Task GemininSectigiKategoriyiDondurur(string metin)
    {
        _sunucu.Govde = Cevap(metin);
        GeminiServisi servis = ServisOlustur();

        Kategori? oneri = await servis.KategoriOnerAsync("Vapur bileti", _kategoriler);

        Assert.Equal("Ulaşım", oneri?.Ad);
        Assert.Null(servis.SonHata);
    }

    [Fact]
    public async Task IstekteAnahtarBaslikta_SoruVeKategorilerGovdedeGider()
    {
        _sunucu.Govde = Cevap("Market");

        await ServisOlustur().KategoriOnerAsync("\"Çilek\" aldım", _kategoriler);

        Assert.Equal("test-anahtar", _sunucu.GelenAnahtar);
        Assert.DoesNotContain("test-anahtar", _sunucu.GelenAdres);
        JsonElement istek = JsonDocument.Parse(_sunucu.GelenGovde).RootElement;
        string soru = istek.GetProperty("input").GetString()!;
        Assert.Contains("\"Çilek\" aldım", soru);
        Assert.Contains("Market, Ulaşım, Diğer", soru);
        Assert.False(istek.GetProperty("store").GetBoolean());
    }

    [Theory]
    [InlineData("Yok")]
    [InlineData("Uzay Yolculuğu")]
    public async Task ListedeOlmayanCevaptaOneriVermez(string metin)
    {
        _sunucu.Govde = Cevap(metin);

        Assert.Null(await ServisOlustur().KategoriOnerAsync("Migros", _kategoriler));
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, "anahtar")]
    [InlineData(HttpStatusCode.TooManyRequests, "sınırı")]
    [InlineData(HttpStatusCode.InternalServerError, "ulaşılamadı")]
    public async Task SunucuHataVerirseYedekServisOnerir(HttpStatusCode kod, string mesajdaGecen)
    {
        _sunucu.Kod = kod;
        GeminiServisi servis = ServisOlustur();

        Kategori? oneri = await servis.KategoriOnerAsync("Migros", _kategoriler);

        Assert.Equal("Market", oneri?.Ad);
        Assert.Contains(mesajdaGecen, servis.SonHata);
    }

    [Fact]
    public async Task InternetYoksaYedekServisOnerir()
    {
        _sunucu.Hata = new HttpRequestException("bağlantı yok");
        GeminiServisi servis = ServisOlustur();

        Assert.Equal("Market", (await servis.KategoriOnerAsync("Migros", _kategoriler))?.Ad);
        Assert.Contains("ulaşılamadı", servis.SonHata);
    }

    [Fact]
    public async Task CevapGecikirseYedekServisOnerir()
    {
        _sunucu.Hata = new TaskCanceledException();

        Assert.Equal("Market", (await ServisOlustur().KategoriOnerAsync("Migros", _kategoriler))?.Ad);
    }

    [Theory]
    [InlineData("<html>Giriş yapın</html>")]
    [InlineData("{}")]
    [InlineData("{\"steps\":[]}")]
    [InlineData("null")]
    public async Task CevapAnlasilmazsaYedekServisOnerir(string govde)
    {
        _sunucu.Govde = govde;

        Assert.Equal("Market", (await ServisOlustur().KategoriOnerAsync("Migros", _kategoriler))?.Ad);
    }

    [Fact]
    public async Task AnahtarYoksaInterneteCikmadanYedekServisOnerir()
    {
        GeminiServisi servis = ServisOlustur(anahtar: "");

        Assert.Equal("Market", (await servis.KategoriOnerAsync("Migros", _kategoriler))?.Ad);
        Assert.Equal(0, _sunucu.IstekSayisi);
        Assert.NotNull(servis.SonHata);
    }

    [Fact]
    public async Task BosAciklamadaInterneteCikmaz()
    {
        Assert.Null(await ServisOlustur().KategoriOnerAsync("  ", _kategoriler));
        Assert.Equal(0, _sunucu.IstekSayisi);
    }

    private static readonly AylikOzet Ozet = new(2026, 12, 20000m, 1200m);
    private static readonly List<KategoriHarcama> Harcamalar = [new(3, "Market", 1200m)];
    private static readonly List<ButceDurumu> Butceler =
        [new(new Butce(3, 2026, 12, 1000m) { Kategori = new Kategori("Market", KategoriTuru.Gider) }, 1200m)];

    [Fact]
    public async Task AylikAnaliz_GemininYazdigiMetniDondurur()
    {
        _sunucu.Govde = Cevap("Market harcaman yüksek.\n");
        GeminiServisi servis = ServisOlustur();

        AiAnaliz analiz = await servis.AylikAnalizAsync(Ozet, Harcamalar, Butceler);

        Assert.Equal("Market harcaman yüksek.", analiz.Metin);
        Assert.Equal("Gemini", analiz.Kaynak);
        Assert.Equal((2026, 12), (analiz.Yil, analiz.Ay));
        Assert.Null(servis.SonHata);
    }

    [Fact]
    public async Task AylikAnaliz_ToplamlariVeButceyiSorar()
    {
        _sunucu.Govde = Cevap("Tamam");

        await ServisOlustur().AylikAnalizAsync(Ozet, Harcamalar, Butceler);

        string soru = JsonDocument.Parse(_sunucu.GelenGovde).RootElement.GetProperty("input").GetString()!;
        Assert.Contains("Toplam gelir: 20.000,00 TL", soru);
        Assert.Contains("Market 1.200,00 TL", soru);
        Assert.Contains("Market limiti 1.000,00 TL", soru);
    }

    [Fact]
    public async Task AylikAnaliz_InternetYoksaYedekYazar()
    {
        _sunucu.Hata = new HttpRequestException("bağlantı yok");
        GeminiServisi servis = ServisOlustur();

        AiAnaliz analiz = await servis.AylikAnalizAsync(Ozet, Harcamalar, Butceler);

        Assert.Equal("Yedek", analiz.Kaynak);
        Assert.Contains("ulaşılamadı", servis.SonHata);
    }

    [Fact]
    public async Task AylikAnaliz_GeminiBosluktanIbaretCevapVerirseYedekYazar()
    {
        _sunucu.Govde = Cevap(" \n");

        Assert.Equal("Yedek", (await ServisOlustur().AylikAnalizAsync(Ozet, Harcamalar, Butceler)).Kaynak);
    }

    [Fact]
    public async Task AylikAnaliz_AnahtarYoksaInterneteCikmaz()
    {
        AiAnaliz analiz = await ServisOlustur(anahtar: "").AylikAnalizAsync(Ozet, Harcamalar, Butceler);

        Assert.Equal("Yedek", analiz.Kaynak);
        Assert.Equal(0, _sunucu.IstekSayisi);
    }

    private class SahteSunucu : HttpMessageHandler
    {
        public HttpStatusCode Kod = HttpStatusCode.OK;
        public string Govde = "";
        public Exception? Hata;

        public int IstekSayisi;
        public string GelenAdres = "";
        public string GelenAnahtar = "";
        public string GelenGovde = "";

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage istek, CancellationToken iptal)
        {
            IstekSayisi++;
            GelenAdres = istek.RequestUri!.ToString();
            GelenAnahtar = istek.Headers.GetValues("x-goog-api-key").Single();
            GelenGovde = await istek.Content!.ReadAsStringAsync(iptal);

            if (Hata != null)
                throw Hata;
            return new HttpResponseMessage(Kod) { Content = new StringContent(Govde) };
        }
    }
}
