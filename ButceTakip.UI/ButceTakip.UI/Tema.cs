using DevExpress.LookAndFeel;

namespace ButceTakip.UI
{
    // Programın koyu veya açık görünümünü ve temaya uyan renkleri tek yerden verir
    public static class Tema
    {
        public static bool Koyu { get; private set; }

        // Koyu zeminde açık, açık zeminde koyu tonlar okunur
        public static Color GelirRengi => Koyu ? Color.FromArgb(94, 214, 140) : Color.ForestGreen;
        public static Color GiderRengi => Koyu ? Color.FromArgb(255, 128, 120) : Color.Firebrick;

        // DevExpress temayı açık olan bütün pencerelere kendisi uygular
        public static void Uygula(bool koyu)
        {
            Koyu = koyu;

            if (koyu)
                UserLookAndFeel.Default.SetSkinStyle(SkinSvgPalette.WXI.Darkness);
            else
                UserLookAndFeel.Default.SetSkinStyle(SkinSvgPalette.WXI.Default);
        }
    }
}
