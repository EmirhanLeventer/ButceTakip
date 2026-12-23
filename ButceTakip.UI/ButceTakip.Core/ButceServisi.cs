namespace ButceTakip.Core;

public class ButceServisi
{
    private readonly IRepository<Butce> _butceler;
    private readonly OzetServisi _ozet;

    public ButceServisi(IRepository<Butce> butceler, OzetServisi ozet)
    {
        _butceler = butceler;
        _ozet = ozet;
    }

    // Ayın bütçelerini harcamalarla karşılaştırır, limite en yakın olan en üstte
    public List<ButceDurumu> DurumlariGetir(int yil, int ay)
    {
        List<KategoriHarcama> harcamalar = _ozet.KategoriyeGoreHarcama(yil, ay);
        List<ButceDurumu> durumlar = new();

        foreach (Butce butce in _butceler.Listele().Where(b => b.Yil == yil && b.Ay == ay))
        {
            // O kategoride hiç harcama yoksa 0 kabul edilir
            KategoriHarcama? harcama = harcamalar.FirstOrDefault(h => h.KategoriId == butce.KategoriId);
            durumlar.Add(new ButceDurumu(butce, harcama?.Toplam ?? 0));
        }

        return durumlar.OrderByDescending(d => d.KullanimYuzdesi).ToList();
    }

    public List<ButceDurumu> AsilanlariGetir(int yil, int ay) =>
        DurumlariGetir(yil, ay).Where(d => d.Asildi).ToList();
}
