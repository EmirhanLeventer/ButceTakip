namespace ButceTakip.Core;

// Bir ay için yazılmış ve kaydedilmiş analiz
public class AiAnaliz
{
    private int _ay;
    private string _metin = string.Empty;

    public int Id { get; set; }
    public int Yil { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;

    // Analizi kimin yazdığı: "Gemini" veya "Yedek"
    public string Kaynak { get; set; }

    public int Ay
    {
        get => _ay;
        set
        {
            if (value < 1 || value > 12)
                throw new ArgumentException("Ay 1 ile 12 arasında olmalıdır.");
            _ay = value;
        }
    }

    public string Metin
    {
        get => _metin;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Analiz metni boş olamaz.");
            _metin = value.Trim();
        }
    }

    public AiAnaliz(int yil, int ay, string metin, string kaynak)
    {
        Yil = yil;
        Ay = ay;
        Metin = metin;
        Kaynak = kaynak;
    }
}
