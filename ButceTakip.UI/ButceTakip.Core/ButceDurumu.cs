namespace ButceTakip.Core;

// Bir bütçenin o ayki durumu: limit ne, ne kadar harcandı
public class ButceDurumu
{
    public int ButceId { get; }
    public int KategoriId { get; }
    public string KategoriAdi { get; }
    public decimal Limit { get; }
    public decimal Harcanan { get; }
    public bool Asildi { get; }

    // Limit aşıldıysa eksi çıkar
    public decimal Kalan => Limit - Harcanan;

    public decimal KullanimYuzdesi => Math.Round(Harcanan / Limit * 100, 1);

    public ButceDurumu(Butce butce, decimal harcanan)
    {
        ButceId = butce.Id;
        KategoriId = butce.KategoriId;
        KategoriAdi = butce.Kategori?.Ad ?? "Kategorisiz";
        Limit = butce.Limit;
        Harcanan = harcanan;
        Asildi = butce.AsildiMi(harcanan);
    }
}
