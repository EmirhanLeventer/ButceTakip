using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net.Http;
using ButceTakip.Core;
using ButceTakip.Data;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;

namespace ButceTakip.UI
{
    public partial class AnaForm : RibbonForm
    {
        private const int SonIslemSayisi = 8;

        private static readonly CultureInfo Turkce = new("tr-TR");

        // Bütün istekler aynı HttpClient ile gönderilir
        private static readonly HttpClient Istemci = new();

        private readonly ButceDbContext _db;
        private readonly AnahtarDeposu _anahtarDeposu;
        private readonly IslemRepository _islemler;
        private readonly HesapRepository _hesaplar;
        private readonly OzetServisi _ozet;
        private readonly ButceServisi _butce;

        // Ekranda gösterilen ay, her zaman ayın 1'i
        private DateTime _ay;

        public AnaForm(ButceDbContext db, AnahtarDeposu anahtarDeposu)
        {
            InitializeComponent();

            _db = db;
            _anahtarDeposu = anahtarDeposu;
            _islemler = new IslemRepository(db);
            _hesaplar = new HesapRepository(db);
            _ozet = new OzetServisi(_islemler);
            _butce = new ButceServisi(new ButceRepository(db), _ozet);

            _ay = BuAy();
        }

        private static DateTime BuAy() => new(DateTime.Today.Year, DateTime.Today.Month, 1);

        private void AnaForm_Load(object sender, EventArgs e) => EkraniYenile();

        private void btnOncekiAy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) =>
            AyDegistir(_ay.AddMonths(-1));

        private void btnBuAy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) =>
            AyDegistir(BuAy());

        private void btnSonrakiAy_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) =>
            AyDegistir(_ay.AddMonths(1));

        private void btnYenile_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) =>
            EkraniYenile();

        private void btnIslemler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) =>
            EkranAc(new IslemlerForm(_db, YapayZekaOlustur()));

        private void btnKategoriler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) =>
            EkranAc(new KategorilerForm(_db));

        private void btnHesaplar_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) =>
            EkranAc(new HesaplarForm(_db));

        private void btnButceler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) =>
            EkranAc(new ButcelerForm(_db, _ay));

        private void btnOzet_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) =>
            EkranAc(new OzetForm(_db, _ay));

        private void btnAnaliz_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) =>
            EkranAc(new AnalizForm(_db, _ay, YapayZekaOlustur()));

        private void btnAyarlar_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) =>
            EkranAc(new AyarlarForm(_anahtarDeposu));

        private void btnTema_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Tema.Uygula(!Tema.Koyu);
            // Gelir ve gider renkleri yeni temaya göre yazılsın
            EkraniYenile();
        }

        private void btnPdf_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                List<Islem> islemler = _ozet.AyinIslemleri(_ay.Year, _ay.Month);
                if (islemler.Count == 0)
                {
                    XtraMessageBox.Show("Bu ayda işlem yok, rapor hazırlanamaz.",
                        "PDF Rapor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var pencere = new SaveFileDialog
                {
                    Title = "Raporu Kaydet",
                    Filter = "PDF dosyası (*.pdf)|*.pdf",
                    FileName = $"Butce_Raporu_{_ay:yyyy_MM}.pdf"
                };
                if (pencere.ShowDialog(this) != DialogResult.OK)
                    return;

                RaporuKaydet(islemler, pencere.FileName);

                if (XtraMessageBox.Show("Rapor kaydedildi. Şimdi açılsın mı?",
                        "PDF Rapor", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
            }
            catch (IOException)
            {
                XtraMessageBox.Show(
                    "Rapor kaydedilemedi. Aynı adlı PDF açıksa kapatıp tekrar deneyin.",
                    "PDF Rapor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception hata)
            {
                XtraMessageBox.Show(
                    "Rapor hazırlanamadı: " + hata.Message,
                    "Bütçe Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RaporuKaydet(List<Islem> islemler, string dosya)
        {
            // Rapor yeni analiz yazdırmaz, varsa kayıtlı son analizi kullanır
            var analizler = new AnalizServisi(new Repository<AiAnaliz>(_db), _ozet, _butce, YapayZekaOlustur());

            using var rapor = new AylikRapor(
                _ozet.AylikOzetGetir(_ay.Year, _ay.Month),
                _ozet.KategoriyeGoreHarcama(_ay.Year, _ay.Month),
                _butce.DurumlariGetir(_ay.Year, _ay.Month),
                islemler,
                analizler.SonAnalizGetir(_ay.Year, _ay.Month));

            rapor.ExportToPdf(dosya);
        }

        // Her açılışta anahtar yeniden okunur, ayarlarda değişince program kapatılmadan geçerli olur
        private GeminiServisi YapayZekaOlustur() =>
            new(Istemci, _anahtarDeposu.Oku(), new YedekKategoriServisi());

        private void EkranAc(XtraForm form)
        {
            using (form)
                form.ShowDialog(this);

            // Kayıtlar değişmiş olabilir, toplamlar yeniden hesaplansın
            EkraniYenile();
        }

        private void AyDegistir(DateTime ay)
        {
            _ay = ay;
            EkraniYenile();
        }

        private void EkraniYenile()
        {
            try
            {
                // Bellekteki eski kayıtları bırak, veritabanındaki güncel hali okunsun
                _db.ChangeTracker.Clear();

                lblAy.Text = _ay.ToString("MMMM yyyy", Turkce);
                KartlariDoldur();
                UyarilariDoldur();
                SonIslemleriDoldur();
            }
            catch (Exception hata)
            {
                XtraMessageBox.Show(
                    "Bilgiler yüklenemedi: " + hata.Message,
                    "Bütçe Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KartlariDoldur()
        {
            AylikOzet ozet = _ozet.AylikOzetGetir(_ay.Year, _ay.Month);

            lblGelir.Text = ParaBicimi.Yaz(ozet.ToplamGelir);
            lblGider.Text = ParaBicimi.Yaz(ozet.ToplamGider);
            lblNet.Text = ParaBicimi.Yaz(ozet.Net);
            lblBakiye.Text = ParaBicimi.Yaz(_hesaplar.Listele().Sum(h => h.GuncelBakiye()));

            lblGelir.Appearance.ForeColor = Tema.GelirRengi;
            lblGider.Appearance.ForeColor = Tema.GiderRengi;
        }

        // Son işlemlerde gelir yeşil, gider kırmızı yazılır
        private void lstSonIslemler_DrawItem(object sender, ListBoxDrawItemEventArgs e)
        {
            string yazi = e.Item?.ToString() ?? "";
            if (yazi.Contains("   +"))
                e.Appearance.ForeColor = Tema.GelirRengi;
            else if (yazi.Contains("   -"))
                e.Appearance.ForeColor = Tema.GiderRengi;
        }

        private void UyarilariDoldur()
        {
            lstUyarilar.Items.Clear();

            foreach (ButceDurumu durum in _butce.AsilanlariGetir(_ay.Year, _ay.Month))
                lstUyarilar.Items.Add(
                    $"{durum.KategoriAdi}: {ParaBicimi.Yaz(durum.Limit)} limit, {ParaBicimi.Yaz(durum.Harcanan)} harcandı");

            if (lstUyarilar.Items.Count == 0)
                lstUyarilar.Items.Add("Aşılan bütçe yok.");
        }

        private void SonIslemleriDoldur()
        {
            lstSonIslemler.Items.Clear();

            // Liste zaten en yeniden eskiye sıralı geliyor
            var ayinIslemleri = _islemler.Listele()
                .Where(i => i.Tarih.Year == _ay.Year && i.Tarih.Month == _ay.Month)
                .Take(SonIslemSayisi);

            foreach (Islem islem in ayinIslemleri)
            {
                string isaret = islem.BakiyeEtkisi() > 0 ? "+" : "-";
                lstSonIslemler.Items.Add(
                    $"{islem.Tarih:dd.MM.yyyy}   {isaret}{ParaBicimi.Yaz(islem.Tutar)}   {islem.Aciklama} ({islem.Kategori?.Ad})");
            }

            if (lstSonIslemler.Items.Count == 0)
                lstSonIslemler.Items.Add("Bu ayda işlem yok.");
        }
    }
}
