using System.Globalization;

namespace ButceTakip.Core;

public static class ParaBicimi
{
    private static readonly CultureInfo Turkce = new("tr-TR");

    // 1200.5 sayısını "1.200,50 TL" yazar
    public static string Yaz(decimal tutar) => tutar.ToString("N2", Turkce) + " TL";
}
