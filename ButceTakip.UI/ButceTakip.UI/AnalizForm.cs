using System.Globalization;
using ButceTakip.Core;
using ButceTakip.Data;
using DevExpress.XtraEditors;

namespace ButceTakip.UI
{
    // Seçili ayın analizini gösterir, istenince yapay zekaya yenisini yazdırır
    public partial class AnalizForm : XtraForm
    {
        private static readonly CultureInfo Turkce = new("tr-TR");

        private readonly IYapayZekaServisi _yapayZeka;
        private readonly AnalizServisi _servis;

        // Ana ekranda seçili olan ay
        private readonly DateTime _ay;

        public AnalizForm(ButceDbContext db, DateTime ay, IYapayZekaServisi yapayZeka)
        {
            InitializeComponent();

            _ay = ay;
            _yapayZeka = yapayZeka;
            var ozet = new OzetServisi(new IslemRepository(db));
            _servis = new AnalizServisi(new Repository<AiAnaliz>(db), ozet,
                new ButceServisi(new ButceRepository(db), ozet), yapayZeka);

            Text = "Aylık Analiz - " + ay.ToString("MMMM yyyy", Turkce);
        }

        private void AnalizForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Kayıtlı analiz varsa yapay zekaya boşuna tekrar sorulmaz
                AiAnaliz? analiz = _servis.SonAnalizGetir(_ay.Year, _ay.Month);
                if (analiz == null)
                    lblBilgi.Text = "Bu ay için kayıtlı analiz yok.";
                else
                    AnaliziGoster(analiz);
            }
            catch (Exception hata)
            {
                HataGoster("Analiz yüklenemedi: " + hata.Message);
            }
        }

        private async void btnAnaliz_Click(object sender, EventArgs e)
        {
            btnAnaliz.Enabled = false;
            lblBilgi.Text = "Analiz hazırlanıyor...";

            try
            {
                AiAnaliz analiz = await _servis.OlusturAsync(_ay.Year, _ay.Month);

                // Cevap beklenirken pencere kapatılmış olabilir
                if (IsDisposed)
                    return;

                AnaliziGoster(analiz);

                // Gemini kullanılamadıysa sebebi de yazılsın
                if (_yapayZeka is GeminiServisi { SonHata: not null } gemini)
                    lblBilgi.Text += "\n" + gemini.SonHata;
            }
            catch (Exception hata)
            {
                if (IsDisposed)
                    return;

                lblBilgi.Text = "Analiz yapılamadı.";
                if (hata is ArgumentException)
                    XtraMessageBox.Show(hata.Message, "Aylık Analiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    HataGoster("Analiz yapılamadı: " + hata.Message);
            }

            btnAnaliz.Enabled = true;
        }

        // Yedek servisin yazdığı metin yapay zeka yazmış gibi gösterilmez
        private void AnaliziGoster(AiAnaliz analiz)
        {
            string yazan = analiz.Kaynak == "Gemini"
                ? "Yapay zeka (Gemini) yazdı"
                : "Yedek analiz, yapay zeka kullanılmadı";

            lblBilgi.Text = $"{yazan} - {analiz.Tarih:dd.MM.yyyy HH:mm}";
            txtAnaliz.Text = analiz.Metin;
        }

        private void HataGoster(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Bütçe Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
