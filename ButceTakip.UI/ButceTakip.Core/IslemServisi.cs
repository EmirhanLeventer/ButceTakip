namespace ButceTakip.Core;

// İşlemi kontrol eder, uygunsa kaydeder
public class IslemServisi
{
    private readonly IRepository<Islem> _islemler;
    private readonly IRepository<Kategori> _kategoriler;
    private readonly IRepository<Hesap> _hesaplar;

    public IslemServisi(
        IRepository<Islem> islemler,
        IRepository<Kategori> kategoriler,
        IRepository<Hesap> hesaplar)
    {
        _islemler = islemler;
        _kategoriler = kategoriler;
        _hesaplar = hesaplar;
    }

    public void Ekle(Islem islem)
    {
        Dogrula(islem);
        _islemler.Ekle(islem);
    }

    public void Guncelle(Islem islem)
    {
        Dogrula(islem);
        _islemler.Guncelle(islem);
    }

    // Kurala uymayan işlemde hata fırlatır, form bu mesajı kullanıcıya gösterir
    public void Dogrula(Islem islem)
    {
        Kategori? kategori = _kategoriler.Getir(islem.KategoriId);
        if (kategori == null)
            throw new ArgumentException("Lütfen bir kategori seçin.");

        if (_hesaplar.Getir(islem.HesapId) == null)
            throw new ArgumentException("Lütfen bir hesap seçin.");

        // Yıl yanlış yazılırsa (ör. 0026) işlem hiçbir ayda görünmezdi
        if (islem.Tarih.Year < 2000 || islem.Tarih.Year > 2100)
            throw new ArgumentException("Lütfen geçerli bir tarih girin.");

        if (islem is Gelir && kategori.Tur != KategoriTuru.Gelir)
            throw new ArgumentException($"\"{kategori.Ad}\" bir gider kategorisi, gelir için kullanılamaz.");

        if (islem is Gider && kategori.Tur != KategoriTuru.Gider)
            throw new ArgumentException($"\"{kategori.Ad}\" bir gelir kategorisi, gider için kullanılamaz.");
    }
}
