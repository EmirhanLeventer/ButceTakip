using System.Globalization;

namespace ButceTakip.Core;

// İnternet veya API anahtarı yokken çalışır: kategoriyi anahtar kelimelerle bulur, analizi hazır cümlelerle yazar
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

    public Task<AiAnaliz> AylikAnalizAsync(
        AylikOzet ozet, List<KategoriHarcama> harcamalar, List<ButceDurumu> butceler)
    {
        List<string> cumleler =
        [
            $"Bu ay {ParaBicimi.Yaz(ozet.ToplamGelir)} gelir, {ParaBicimi.Yaz(ozet.ToplamGider)} gider var."
        ];

        if (ozet.Net < 0)
            cumleler.Add($"Gelirinden {ParaBicimi.Yaz(-ozet.Net)} fazla harcadın.");
        else
            cumleler.Add($"Elinde {ParaBicimi.Yaz(ozet.Net)} kaldı.");

        // Harcamalar çoktan aza sıralı gelir, ilki en yüksek olandır
        if (harcamalar.Count > 0)
            cumleler.Add($"En çok harcama {harcamalar[0].KategoriAdi} kategorisinde: {ParaBicimi.Yaz(harcamalar[0].Toplam)}.");

        foreach (ButceDurumu butce in butceler.Where(b => b.Asildi))
            cumleler.Add($"{butce.KategoriAdi} bütçesi {ParaBicimi.Yaz(-butce.Kalan)} aşıldı.");

        string metin = string.Join(" ", cumleler);
        return Task.FromResult(new AiAnaliz(ozet.Yil, ozet.Ay, metin, "Yedek"));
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
