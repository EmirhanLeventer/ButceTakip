using System.Globalization;
using ButceTakip.Core;
using ButceTakip.Data;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;

namespace ButceTakip.UI
{
    // Seçili ayın özetini iki grafikle gösterir: kategoriye göre gider ve son ayların gelir-gideri
    public partial class OzetForm : XtraForm
    {
        private const int GosterilenAySayisi = 6;

        private static readonly CultureInfo Turkce = new("tr-TR");

        // Renk körü biri de ayırt edebilsin diye yeşil-kırmızı yerine mavi-turuncu
        private static readonly Color GelirRengi = Color.FromArgb(37, 125, 224);
        private static readonly Color GiderRengi = Color.FromArgb(244, 114, 48);

        private readonly OzetServisi _ozet;

        // Ana ekranda seçili olan ay
        private readonly DateTime _ay;

        public OzetForm(ButceDbContext db, DateTime ay)
        {
            InitializeComponent();

            _ay = ay;
            _ozet = new OzetServisi(new IslemRepository(db));

            Text = "Özet - " + ay.ToString("MMMM yyyy", Turkce);
        }

        private void OzetForm_Load(object sender, EventArgs e)
        {
            try
            {
                ToplamlariYaz();
                KategoriGrafiginiCiz();
                AylarGrafiginiCiz();
            }
            catch (Exception hata)
            {
                XtraMessageBox.Show(
                    "Özet hazırlanamadı: " + hata.Message,
                    "Bütçe Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ToplamlariYaz()
        {
            AylikOzet ozet = _ozet.AylikOzetGetir(_ay.Year, _ay.Month);

            lblToplamlar.Text =
                $"Gelir: {ParaBicimi.Yaz(ozet.ToplamGelir)}     Gider: {ParaBicimi.Yaz(ozet.ToplamGider)}     Kalan: {ParaBicimi.Yaz(ozet.Net)}";
        }

        private void KategoriGrafiginiCiz()
        {
            List<KategoriHarcama> harcamalar = _ozet.KategoriyeGoreHarcama(_ay.Year, _ay.Month);
            if (harcamalar.Count == 0)
            {
                grpKategoriler.Text = "Kategoriye göre gider: bu ayda gider yok";
                return;
            }

            Series giderler = SeriOlustur("Gider", GiderRengi);
            foreach (KategoriHarcama harcama in harcamalar)
                giderler.Points.Add(new SeriesPoint(harcama.KategoriAdi, harcama.Toplam));

            chartKategoriler.Series.Add(giderler);

            // Çubuklar yatay dursun, en çok harcanan kategori en üstte olsun
            var diyagram = (XYDiagram)chartKategoriler.Diagram;
            diyagram.Rotated = true;
            diyagram.AxisX.Reverse = true;
            EkseniSadelestir(diyagram);
        }

        private void AylarGrafiginiCiz()
        {
            Series gelirler = SeriOlustur("Gelir", GelirRengi);
            Series giderler = SeriOlustur("Gider", GiderRengi);

            foreach (AylikOzet ozet in _ozet.SonAylariGetir(_ay.Year, _ay.Month, GosterilenAySayisi))
            {
                string ay = new DateTime(ozet.Yil, ozet.Ay, 1).ToString("MMM yy", Turkce);
                gelirler.Points.Add(new SeriesPoint(ay, ozet.ToplamGelir));
                giderler.Points.Add(new SeriesPoint(ay, ozet.ToplamGider));
            }

            chartAylar.Series.AddRange(gelirler, giderler);
            EkseniSadelestir((XYDiagram)chartAylar.Diagram);
        }

        private static Series SeriOlustur(string ad, Color renk)
        {
            var seri = new Series(ad, ViewType.Bar);
            seri.View.Color = renk;
            // "Ara 26" gibi yazılar tarih sanılmasın, düz metin olarak kalsın
            seri.ArgumentScaleType = ScaleType.Qualitative;

            // Çubuğun ucunda yuvarlak tutar, fare üstüne gelince kuruşlu tutar yazar
            seri.LabelsVisibility = DefaultBoolean.True;
            var etiket = (SideBySideBarSeriesLabel)seri.Label;
            etiket.Position = BarSeriesLabelPosition.Top;
            etiket.Border.Visibility = DefaultBoolean.False;
            etiket.LineVisibility = DefaultBoolean.False;
            etiket.TextPattern = "{V:#,#}";
            seri.CrosshairLabelPattern = "{S}: {V:n2} TL";
            return seri;
        }

        // Tutarlar çubukların ucunda yazdığı için tutar ekseni gizlenir
        private static void EkseniSadelestir(XYDiagram diyagram)
        {
            diyagram.AxisY.Visibility = DefaultBoolean.False;
            diyagram.AxisY.GridLines.Visible = false;
            diyagram.AxisX.Tickmarks.Visible = false;
            diyagram.AxisX.Tickmarks.MinorVisible = false;
        }
    }
}
