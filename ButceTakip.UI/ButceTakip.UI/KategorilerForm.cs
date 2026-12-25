using ButceTakip.Core;
using ButceTakip.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace ButceTakip.UI
{
    // Kategorileri tabloda gösterir; ekleme, düzenleme ve silme buradan yapılır
    public partial class KategorilerForm : XtraForm
    {
        private readonly ButceDbContext _db;
        private readonly Repository<Kategori> _kategoriler;
        private readonly KategoriServisi _servis;

        public KategorilerForm(ButceDbContext db)
        {
            InitializeComponent();

            _db = db;
            _kategoriler = new Repository<Kategori>(db);
            _servis = new KategoriServisi(_kategoriler, new IslemRepository(db), new ButceRepository(db));
        }

        private void KategorilerForm_Load(object sender, EventArgs e) => ListeyiYenile();

        private void ListeyiYenile()
        {
            try
            {
                _db.ChangeTracker.Clear();
                gridKategoriler.DataSource = _kategoriler.Listele().OrderBy(k => k.Tur).ThenBy(k => k.Ad).Select(k => new KategoriSatiri(k)).ToList();
            }
            catch (Exception hata)
            {
                HataGoster("Kategoriler yüklenemedi: " + hata.Message);
            }

            DugmeleriAyarla();
        }

        // Tabloda seçili satır, seçim yoksa null
        private KategoriSatiri? SeciliSatir() => viewKategoriler.GetFocusedRow() as KategoriSatiri;

        // Seçili kategori yoksa düzenleme ve silme kapalı olsun
        private void DugmeleriAyarla()
        {
            bool seciliVar = SeciliSatir() != null;
            btnDuzenle.Enabled = seciliVar;
            btnSil.Enabled = seciliVar;
        }

        private void viewKategoriler_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e) =>
            DugmeleriAyarla();

        // Arama sonucu değişince de düğmeler güncellensin
        private void viewKategoriler_RowCountChanged(object sender, EventArgs e) => DugmeleriAyarla();

        private void btnYeni_Click(object sender, EventArgs e) => DuzenlemeAc(null);

        private void btnDuzenle_Click(object sender, EventArgs e) => SeciliyiDuzenle();

        private void viewKategoriler_RowClick(object sender, RowClickEventArgs e)
        {
            // Satıra çift tıklamak da düzenlemeyi açar
            if (e.Clicks == 2)
                SeciliyiDuzenle();
        }

        private void SeciliyiDuzenle()
        {
            KategoriSatiri? satir = SeciliSatir();
            if (satir != null)
                DuzenlemeAc(satir.Id);
        }

        private void DuzenlemeAc(int? kategoriId)
        {
            using var form = new KategoriDuzenleForm(_db, kategoriId);
            if (form.ShowDialog(this) == DialogResult.OK)
                ListeyiYenile();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            KategoriSatiri? satir = SeciliSatir();
            if (satir == null)
                return;

            DialogResult cevap = XtraMessageBox.Show(
                $"\"{satir.Ad}\" kategorisi silinsin mi?",
                "Kategoriyi Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes)
                return;

            try
            {
                _servis.Sil(satir.Id);
            }
            catch (ArgumentException hata)
            {
                // Kategori kullanılıyor, silinemez
                XtraMessageBox.Show(hata.Message, "Kategori Silinemez", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception hata)
            {
                HataGoster("Kategori silinemedi: " + hata.Message);
            }

            ListeyiYenile();
        }

        private void HataGoster(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Bütçe Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
