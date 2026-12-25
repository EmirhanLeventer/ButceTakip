using System.Globalization;

namespace ButceTakip.Core;

// Hesabı kontrol eder, uygunsa kaydeder veya siler
public class HesapServisi
{
    private static readonly CultureInfo Turkce = new("tr-TR");

    private readonly IRepository<Hesap> _hesaplar;
    private readonly IRepository<Islem> _islemler;

    public HesapServisi(IRepository<Hesap> hesaplar, IRepository<Islem> islemler)
    {
        _hesaplar = hesaplar;
        _islemler = islemler;
    }

    public void Ekle(Hesap hesap)
    {
        AyniAdVarMi(hesap);
        _hesaplar.Ekle(hesap);
    }

    public void Guncelle(Hesap hesap)
    {
        AyniAdVarMi(hesap);
        _hesaplar.Guncelle(hesap);
    }

    // İşlemi olan hesap silinmez, yoksa eski kayıtlar bozulur
    public void Sil(int id)
    {
        if (_islemler.Listele().Any(i => i.HesapId == id))
            throw new ArgumentException("Bu hesapta işlem var. Önce işlemleri silin veya başka hesaba taşıyın.");

        _hesaplar.Sil(id);
    }

    // Aynı ad iki kez olmasın. Büyük/küçük harf farkı sayılmaz
    private void AyniAdVarMi(Hesap hesap)
    {
        bool var = _hesaplar.Listele().Any(h =>
            h.Id != hesap.Id &&
            string.Compare(h.Ad, hesap.Ad, Turkce, CompareOptions.IgnoreCase) == 0);

        if (var)
            throw new ArgumentException($"\"{hesap.Ad}\" adında bir hesap zaten var.");
    }
}
