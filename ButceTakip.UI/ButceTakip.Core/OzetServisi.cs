namespace ButceTakip.Core;

public class OzetServisi
{
    private readonly IRepository<Islem> _islemler;

    public OzetServisi(IRepository<Islem> islemler)
    {
        _islemler = islemler;
    }

    public AylikOzet AylikOzetGetir(int yil, int ay)
    {
        List<Islem> islemler = AyinIslemleri(yil, ay);

        decimal gelir = islemler.OfType<Gelir>().Sum(g => g.Tutar);
        decimal gider = islemler.OfType<Gider>().Sum(g => g.Tutar);

        return new AylikOzet(yil, ay, gelir, gider);
    }

    // Verilen ayla biten son ayların özetleri, eskiden yeniye sıralı
    public List<AylikOzet> SonAylariGetir(int yil, int ay, int aySayisi)
    {
        var sonuc = new List<AylikOzet>();

        for (int geri = aySayisi - 1; geri >= 0; geri--)
        {
            // Ocak'tan geri gidince yıl da kendiliğinden azalır
            DateTime tarih = new DateTime(yil, ay, 1).AddMonths(-geri);
            sonuc.Add(AylikOzetGetir(tarih.Year, tarih.Month));
        }

        return sonuc;
    }

    // Giderleri kategoriye göre toplar, en çok harcanan en üstte
    public List<KategoriHarcama> KategoriyeGoreHarcama(int yil, int ay) =>
        AyinIslemleri(yil, ay)
            .OfType<Gider>()
            .GroupBy(g => g.KategoriId)
            .Select(grup => new KategoriHarcama(
                grup.Key,
                grup.First().Kategori?.Ad ?? "Kategorisiz",
                grup.Sum(g => g.Tutar)))
            .OrderByDescending(k => k.Toplam)
            .ToList();

    private List<Islem> AyinIslemleri(int yil, int ay)
    {
        if (ay < 1 || ay > 12)
            throw new ArgumentException("Ay 1 ile 12 arasında olmalıdır.");

        return _islemler.Listele()
            .Where(i => i.Tarih.Year == yil && i.Tarih.Month == ay)
            .ToList();
    }
}
