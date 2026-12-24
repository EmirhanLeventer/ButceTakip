using System.Globalization;

namespace ButceTakip.Core;

// İnternet veya API anahtarı yokken kategoriyi anahtar kelimelere bakarak önerir
public class YedekKategoriServisi : IYapayZekaServisi
{
    // Kelimeler küçük harfle ve Türkçe harf kullanmadan yazılır (bkz. KelimelereAyir)
    private static readonly Dictionary<string, string[]> AnahtarKelimeler = new()
    {
        ["Maaş"] = ["maas", "maasi", "ucret", "avans", "prim"],
        ["Burs"] = ["burs", "bursu", "kyk"],
        ["Market"] = ["market", "migros", "bim", "a101", "sok", "carrefoursa", "bakkal", "manav", "kasap", "firin"],
        ["Kira"] = ["kira", "kirasi", "aidat", "aidati", "yurt"],
        ["Fatura"] = ["fatura", "faturasi", "elektrik", "su", "dogalgaz", "internet", "telefon"],
        ["Ulaşım"] = ["ulasim", "otobus", "dolmus", "metro", "taksi", "benzin", "akaryakit"],
        ["Eğlence"] = ["eglence", "sinema", "konser", "tiyatro", "oyun", "netflix", "spotify", "kafe"]
    };

    public Task<Kategori?> KategoriOnerAsync(string aciklama, List<Kategori> kategoriler)
    {
        return Task.FromResult(KategoriBul(aciklama, kategoriler));
    }

    private static Kategori? KategoriBul(string aciklama, List<Kategori> kategoriler)
    {
        string[] kelimeler = KelimelereAyir(aciklama);

        // Önce kategorinin kendi adı aranır, kullanıcının eklediği kategoriler de böyle bulunur
        foreach (Kategori kategori in kategoriler)
        {
            string[] adKelimeleri = KelimelereAyir(kategori.Ad);
            if (adKelimeleri.Length > 0 && adKelimeleri.All(k => kelimeler.Contains(k)))
                return kategori;
        }

        // Sonra hazır listedeki kelimeler aranır
        foreach (Kategori kategori in kategoriler)
        {
            if (AnahtarKelimeler.TryGetValue(kategori.Ad, out string[]? anahtarlar)
                && anahtarlar.Any(a => kelimeler.Contains(a)))
                return kategori;
        }

        return null;
    }

    // "ŞOK Market-12" yazısını "sok", "market", "12" kelimelerine çevirir
    private static string[] KelimelereAyir(string metin)
    {
        string sade = metin.ToLower(new CultureInfo("tr-TR"))
            .Replace('ı', 'i')
            .Replace('ş', 's')
            .Replace('ğ', 'g')
            .Replace('ü', 'u')
            .Replace('ö', 'o')
            .Replace('ç', 'c');

        return sade.Split([' ', '-', '.', ',', '/', '*', ':', '(', ')', '\''],
            StringSplitOptions.RemoveEmptyEntries);
    }
}
