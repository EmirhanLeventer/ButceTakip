namespace ButceTakip.Core;

// Bir kategoride yapılan toplam harcama
public class KategoriHarcama
{
    public int KategoriId { get; }
    public string KategoriAdi { get; }
    public decimal Toplam { get; }

    public KategoriHarcama(int kategoriId, string kategoriAdi, decimal toplam)
    {
        KategoriId = kategoriId;
        KategoriAdi = kategoriAdi;
        Toplam = toplam;
    }
}
