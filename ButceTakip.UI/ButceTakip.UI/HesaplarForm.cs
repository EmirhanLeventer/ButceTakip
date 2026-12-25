using ButceTakip.Core;
using ButceTakip.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace ButceTakip.UI
{
    // Hesapları tabloda gösterir; ekleme, düzenleme ve silme buradan yapılır
    public partial class HesaplarForm : XtraForm
    {
        private readonly ButceDbContext _db;
        private readonly HesapRepository _hesaplar;
        private readonly HesapServisi _servis;

        public HesaplarForm(ButceDbContext db)
        {
            InitializeComponent();

            _db = db;
            _hesaplar = new HesapRepository(db);
            _servis = new HesapServisi(_hesaplar, new IslemRepository(db));
        }

        private void HesaplarForm_Load(object sender, EventArgs e) => ListeyiYenile();

        private void ListeyiYenile()
        {
            try
            {
                _db.ChangeTracker.Clear();
                gridHesaplar.DataSource = _hesaplar.Listele().OrderBy(h => h.Ad).Select(h => new HesapSatiri(h)).ToList();
            }
            catch (Exception hata)
            {
                HataGoster("Hesaplar yüklenemedi: " + hata.Message);
            }

            DugmeleriAyarla();
        }

        // Tabloda seçili satır, seçim yoksa null
        private HesapSatiri? SeciliSatir() => viewHesaplar.GetFocusedRow() as HesapSatiri;

        // Seçili hesap yoksa düzenleme ve silme kapalı olsun
        private void DugmeleriAyarla()
        {
            bool seciliVar = SeciliSatir() != null;
            btnDuzenle.Enabled = seciliVar;
            btnSil.Enabled = seciliVar;
        }

        private void viewHesaplar_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e) =>
            DugmeleriAyarla();

        // Arama sonucu değişince de düğmeler güncellensin
        private void viewHesaplar_RowCountChanged(object sender, EventArgs e) => DugmeleriAyarla();

        private void btnYeni_Click(object sender, EventArgs e) => DuzenlemeAc(null);

        private void btnDuzenle_Click(object sender, EventArgs e) => SeciliyiDuzenle();

        private void viewHesaplar_RowClick(object sender, RowClickEventArgs e)
        {
            // Satıra çift tıklamak da düzenlemeyi açar
            if (e.Clicks == 2)
                SeciliyiDuzenle();
        }

        private void SeciliyiDuzenle()
        {
            HesapSatiri? satir = SeciliSatir();
            if (satir != null)
                DuzenlemeAc(satir.Id);
        }

        private void DuzenlemeAc(int? hesapId)
        {
            using var form = new HesapDuzenleForm(_db, hesapId);
            if (form.ShowDialog(this) == DialogResult.OK)
                ListeyiYenile();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            HesapSatiri? satir = SeciliSatir();
            if (satir == null)
                return;

            DialogResult cevap = XtraMessageBox.Show(
                $"\"{satir.Ad}\" hesabı silinsin mi?",
                "Hesabı Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes)
                return;

            try
            {
                _servis.Sil(satir.Id);
            }
            catch (ArgumentException hata)
            {
                // Hesap kullanılıyor, silinemez
                XtraMessageBox.Show(hata.Message, "Hesap Silinemez", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception hata)
            {
                HataGoster("Hesap silinemedi: " + hata.Message);
            }

            ListeyiYenile();
        }

        private void HataGoster(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Bütçe Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
