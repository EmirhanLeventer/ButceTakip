namespace ButceTakip.Data;

// Gemini API anahtarını kullanıcının kendi klasöründe saklar, anahtar koda yazılmaz
public class AnahtarDeposu
{
    private readonly string _dosyaYolu;

    public AnahtarDeposu() : this(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ButceTakip"))
    {
    }

    // Testler geçici bir klasör verir
    public AnahtarDeposu(string klasor)
    {
        Directory.CreateDirectory(klasor);
        _dosyaYolu = Path.Combine(klasor, "gemini_anahtar.txt");
    }

    // Anahtar kaydedilmemişse boş yazı döner
    public string Oku() =>
        File.Exists(_dosyaYolu) ? File.ReadAllText(_dosyaYolu).Trim() : "";

    public void Kaydet(string anahtar)
    {
        anahtar = anahtar.Trim();
        if (anahtar == "")
            throw new ArgumentException("API anahtarı boş bırakılamaz.");
        if (!anahtar.All(k => char.IsAsciiLetterOrDigit(k) || k is '-' or '_' or '.'))
            throw new ArgumentException("API anahtarında geçersiz karakter var, tekrar kopyalayın.");

        File.WriteAllText(_dosyaYolu, anahtar);
    }

    public void Sil() => File.Delete(_dosyaYolu);
}
