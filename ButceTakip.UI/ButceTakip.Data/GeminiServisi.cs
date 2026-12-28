using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ButceTakip.Core;

namespace ButceTakip.Data;

// Kategoriyi ve aylık analizi internetten Gemini'ye sorar, ulaşamazsa yedek servisi kullanır
public class GeminiServisi : IYapayZekaServisi
{
    private const string Adres = "https://generativelanguage.googleapis.com/v1beta/interactions";
    private const string Model = "gemini-3.5-flash-lite";

    private readonly HttpClient _istemci;
    private readonly string _anahtar;
    private readonly IYapayZekaServisi _yedek;

    // Gemini kullanılamadıysa sebebi burada durur, form isterse kullanıcıya gösterir
    public string? SonHata { get; private set; }

    public GeminiServisi(HttpClient istemci, string anahtar, IYapayZekaServisi yedek)
    {
        _istemci = istemci;
        _anahtar = anahtar;
        _yedek = yedek;
    }

    public async Task<Kategori?> KategoriOnerAsync(string aciklama, List<Kategori> kategoriler)
    {
        SonHata = null;
        if (string.IsNullOrWhiteSpace(aciklama) || kategoriler.Count == 0)
            return null;

        if (_anahtar == "")
        {
            SonHata = "Gemini API anahtarı girilmemiş.";
            return await _yedek.KategoriOnerAsync(aciklama, kategoriler);
        }

        try
        {
            string cevap = await SorAsync(SoruHazirla(aciklama, kategoriler));

            // Cevap "Market." veya "**Market**" gibi gelebilir, adın çevresindeki işaretler atılır
            string ad = cevap.Trim(' ', '\n', '\r', '.', '*', '"');

            // Listede olmayan bir ad gelirse null döner, seçimi kullanıcı yapar
            return kategoriler.FirstOrDefault(k =>
                k.Ad.Equals(ad, StringComparison.OrdinalIgnoreCase));
        }
        catch (Exception hata) when (hata is HttpRequestException or TaskCanceledException or JsonException)
        {
            SonHata = HataMesaji(hata);
            return await _yedek.KategoriOnerAsync(aciklama, kategoriler);
        }
    }

    public async Task<AiAnaliz> AylikAnalizAsync(
        AylikOzet ozet, List<KategoriHarcama> harcamalar, List<ButceDurumu> butceler)
    {
        SonHata = null;
        if (_anahtar == "")
        {
            SonHata = "Gemini API anahtarı girilmemiş.";
            return await _yedek.AylikAnalizAsync(ozet, harcamalar, butceler);
        }

        try
        {
            string cevap = await SorAsync(AnalizSorusuHazirla(ozet, harcamalar, butceler));
            return new AiAnaliz(ozet.Yil, ozet.Ay, cevap, "Gemini");
        }
        catch (Exception hata) when (hata is HttpRequestException or TaskCanceledException or JsonException)
        {
            SonHata = HataMesaji(hata);
            return await _yedek.AylikAnalizAsync(ozet, harcamalar, butceler);
        }
    }

    // Sadece toplamlar gider, tek tek işlemler ve açıklamaları gönderilmez
    private static string AnalizSorusuHazirla(
        AylikOzet ozet, List<KategoriHarcama> harcamalar, List<ButceDurumu> butceler)
    {
        string harcamaListesi = string.Join(", ",
            harcamalar.Select(h => $"{h.KategoriAdi} {ParaBicimi.Yaz(h.Toplam)}"));
        string butceListesi = string.Join(", ",
            butceler.Select(b => $"{b.KategoriAdi} limiti {ParaBicimi.Yaz(b.Limit)}, harcanan {ParaBicimi.Yaz(b.Harcanan)}"));

        return $"""
            Bir kişisel bütçe uygulamasında aylık harcamaları yorumluyorsun.
            Ay: {ozet.Ay}/{ozet.Yil}
            Toplam gelir: {ParaBicimi.Yaz(ozet.ToplamGelir)}
            Toplam gider: {ParaBicimi.Yaz(ozet.ToplamGider)}
            Kategoriye göre harcama: {harcamaListesi}
            Bütçeler: {butceListesi}
            Türkçe, en fazla 5 kısa cümle yaz: durumu özetle ve bir iki tasarruf önerisi ver.
            Sadece bu sayıları kullan. Yatırım tavsiyesi verme. Düz metin yaz, başlık ve madde işareti kullanma.
            """;
    }

    private static string SoruHazirla(string aciklama, List<Kategori> kategoriler)
    {
        string adlar = string.Join(", ", kategoriler.Select(k => k.Ad));
        return $"""
            Bir bütçe uygulamasında işlemin kategorisini seçiyorsun.
            Kategoriler: {adlar}
            İşlem açıklaması: {aciklama}
            Sadece listedeki uygun kategorinin adını yaz. Emin değilsen Yok yaz.
            """;
    }

    // Soruyu gönderir, Gemini'nin yazdığı metni döndürür
    private async Task<string> SorAsync(string soru)
    {
        using HttpRequestMessage istek = new(HttpMethod.Post, Adres);
        istek.Headers.Add("x-goog-api-key", _anahtar);
        istek.Headers.Add("Api-Revision", "2026-05-20");
        // store = false: soru ve cevap Google'da kayıtlı konuşma olarak tutulmasın
        istek.Content = JsonContent.Create(new { model = Model, input = soru, store = false });

        // 10 saniyede cevap gelmezse beklemeyi bırak
        using CancellationTokenSource sure = new(TimeSpan.FromSeconds(10));
        using HttpResponseMessage yanit = await _istemci.SendAsync(istek, sure.Token);
        yanit.EnsureSuccessStatusCode();

        string json = await yanit.Content.ReadAsStringAsync(sure.Token);
        GeminiCevabi? cevap = JsonSerializer.Deserialize<GeminiCevabi>(json, JsonSerializerOptions.Web);

        Adim? sonuc = cevap?.Steps?.LastOrDefault(a => a.Type == "model_output");
        string metin = string.Concat(sonuc?.Content?.Select(i => i.Text) ?? []);
        if (string.IsNullOrWhiteSpace(metin))
            throw new JsonException("Gemini cevabında metin yok.");
        return metin;
    }

    private static string HataMesaji(Exception hata) => hata switch
    {
        HttpRequestException { StatusCode: HttpStatusCode.TooManyRequests } =>
            "Gemini kullanım sınırı doldu, biraz sonra tekrar deneyin.",
        HttpRequestException { StatusCode: HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden } =>
            "Gemini isteği kabul etmedi, API anahtarını kontrol edin.",
        JsonException => "Gemini'nin cevabı anlaşılamadı.",
        _ => "Gemini'ye ulaşılamadı, internet bağlantısını kontrol edin."
    };

    // Gelen JSON'un sadece bize lazım olan kısmı
    private record GeminiCevabi(List<Adim>? Steps);
    private record Adim(string? Type, List<Icerik>? Content);
    private record Icerik(string? Text);
}
