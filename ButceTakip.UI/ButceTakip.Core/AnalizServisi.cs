namespace ButceTakip.Core;

// Ayın verilerini toplar, yapay zekaya yorumlatır ve sonucu kaydeder
public class AnalizServisi
{
    private readonly IRepository<AiAnaliz> _analizler;
    private readonly OzetServisi _ozet;
    private readonly ButceServisi _butce;
    private readonly IYapayZekaServisi _yapayZeka;

    public AnalizServisi(IRepository<AiAnaliz> analizler, OzetServisi ozet,
        ButceServisi butce, IYapayZekaServisi yapayZeka)
    {
        _analizler = analizler;
        _ozet = ozet;
        _butce = butce;
        _yapayZeka = yapayZeka;
    }

    public async Task<AiAnaliz> OlusturAsync(int yil, int ay)
    {
        AylikOzet ozet = _ozet.AylikOzetGetir(yil, ay);
        if (ozet.ToplamGelir == 0 && ozet.ToplamGider == 0)
            throw new ArgumentException("Bu ayda işlem yok, analiz yapılamaz.");

        AiAnaliz analiz = await _yapayZeka.AylikAnalizAsync(
            ozet, _ozet.KategoriyeGoreHarcama(yil, ay), _butce.DurumlariGetir(yil, ay));

        _analizler.Ekle(analiz);
        return analiz;
    }

    // Ayın kayıtlı son analizini getirir, hiç yoksa null döner
    public AiAnaliz? SonAnalizGetir(int yil, int ay) =>
        _analizler.Listele()
            .Where(a => a.Yil == yil && a.Ay == ay)
            .OrderByDescending(a => a.Id)
            .FirstOrDefault();
}
