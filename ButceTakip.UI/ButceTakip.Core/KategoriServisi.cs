using System.Globalization;

namespace ButceTakip.Core;

// Kategoriyi kontrol eder, uygunsa kaydeder veya siler
public class KategoriServisi
{
    private static readonly CultureInfo Turkce = new("tr-TR");

    private readonly IRepository<Kategori> _kategoriler;
    private readonly IRepository<Islem> _islemler;
    private readonly IRepository<Butce> _butceler;

    public KategoriServisi(
        IRepository<Kategori> kategoriler,
        IRepository<Islem> islemler,
        IRepository<Butce> butceler)
    {
        _kategoriler = kategoriler;
        _islemler = islemler;
        _butceler = butceler;
    }

    public void Ekle(Kategori kategori)
    {
        AyniAdVarMi(kategori);
        _kategoriler.Ekle(kategori);
    }

    public void Guncelle(Kategori kategori)
    {
        AyniAdVarMi(kategori);
        _kategoriler.Guncelle(kategori);
    }

    // İşlemi veya bütçesi olan kategori silinmez, yoksa eski kayıtlar bozulur
    public void Sil(int id)
    {
        if (_islemler.Listele().Any(i => i.KategoriId == id))
            throw new ArgumentException("Bu kategoride işlem var. Önce işlemleri silin veya başka kategoriye taşıyın.");

        if (_butceler.Listele().Any(b => b.KategoriId == id))
            throw new ArgumentException("Bu kategorinin bütçesi var. Önce bütçeyi silin.");

        _kategoriler.Sil(id);
    }

    // Aynı türde aynı ad iki kez olmasın. Büyük/küçük harf farkı sayılmaz
    private void AyniAdVarMi(Kategori kategori)
    {
        bool var = _kategoriler.Listele().Any(k =>
            k.Id != kategori.Id &&
            k.Tur == kategori.Tur &&
            string.Compare(k.Ad, kategori.Ad, Turkce, CompareOptions.IgnoreCase) == 0);

        if (var)
            throw new ArgumentException($"\"{kategori.Ad}\" adında bir kategori zaten var.");
    }
}
