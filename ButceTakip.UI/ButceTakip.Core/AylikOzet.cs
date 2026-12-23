namespace ButceTakip.Core;

// Bir ayın toplam geliri ve gideri
public class AylikOzet
{
    public int Yil { get; }
    public int Ay { get; }
    public decimal ToplamGelir { get; }
    public decimal ToplamGider { get; }

    public decimal Net => ToplamGelir - ToplamGider;

    public AylikOzet(int yil, int ay, decimal toplamGelir, decimal toplamGider)
    {
        Yil = yil;
        Ay = ay;
        ToplamGelir = toplamGelir;
        ToplamGider = toplamGider;
    }
}
