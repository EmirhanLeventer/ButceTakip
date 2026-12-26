namespace ButceTakip.Core;

// Bütçeyi kontrol eder, uygunsa kaydeder
public class ButceKayitServisi
{
    private readonly IRepository<Butce> _butceler;
    private readonly IRepository<Kategori> _kategoriler;

    public ButceKayitServisi(IRepository<Butce> butceler, IRepository<Kategori> kategoriler)
    {
        _butceler = butceler;
        _kategoriler = kategoriler;
    }

    public void Ekle(Butce butce)
    {
        Dogrula(butce);
        _butceler.Ekle(butce);
    }

    public void Guncelle(Butce butce)
    {
        Dogrula(butce);
        _butceler.Guncelle(butce);
    }

    private void Dogrula(Butce butce)
    {
        Kategori? kategori = _kategoriler.Getir(butce.KategoriId);
        if (kategori == null)
            throw new ArgumentException("Lütfen bir kategori seçin.");

        if (kategori.Tur != KategoriTuru.Gider)
            throw new ArgumentException("Bütçe sadece gider kategorisine konabilir.");

        // Bir kategorinin aynı ayda tek bütçesi olur
        bool var = _butceler.Listele().Any(b =>
            b.Id != butce.Id &&
            b.KategoriId == butce.KategoriId &&
            b.Yil == butce.Yil &&
            b.Ay == butce.Ay);

        if (var)
            throw new ArgumentException($"\"{kategori.Ad}\" için bu ayda zaten bütçe var. Limiti değiştirmek için onu düzenleyin.");
    }
}
