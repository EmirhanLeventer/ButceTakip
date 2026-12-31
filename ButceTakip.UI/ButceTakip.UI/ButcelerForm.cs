using System.Globalization;
using ButceTakip.Core;
using ButceTakip.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace ButceTakip.UI
{
    // Bir ayın bütçelerini harcamalarla birlikte gösterir; ekleme, düzenleme ve silme buradan yapılır
    public partial class ButcelerForm : XtraForm
    {
        private readonly ButceDbContext _db;
        private readonly ButceRepository _butceler;
        private readonly ButceServisi _servis;

        // Ana ekranda seçili olan ay
        private readonly DateTime _ay;

        public ButcelerForm(ButceDbContext db, DateTime ay)
        {
            InitializeComponent();
            KullanimCubuguEkle();

            _db = db;
            _ay = ay;
            _butceler = new ButceRepository(db);
            _servis = new ButceServisi(_butceler, new OzetServisi(new IslemRepository(db)));

            Text = "Bütçeler - " + ay.ToString("MMMM yyyy", new CultureInfo("tr-TR"));
        }

        private void ButcelerForm_Load(object sender, EventArgs e) => ListeyiYenile();

        private void ListeyiYenile()
        {
            try
            {
                _db.ChangeTracker.Clear();
                gridButceler.DataSource = _servis.DurumlariGetir(_ay.Year, _ay.Month).Select(d => new ButceSatiri(d)).ToList();
            }
            catch (Exception hata)
            {
                HataGoster("Bütçeler yüklenemedi: " + hata.Message);
            }

            DugmeleriAyarla();
        }

        // Tabloda seçili satır, seçim yoksa null
        private ButceSatiri? SeciliSatir() => viewButceler.GetFocusedRow() as ButceSatiri;

        // Seçili bütçe yoksa düzenleme ve silme kapalı olsun
        private void DugmeleriAyarla()
        {
            bool seciliVar = SeciliSatir() != null;
            btnDuzenle.Enabled = seciliVar;
            btnSil.Enabled = seciliVar;
        }

        private void viewButceler_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e) =>
            DugmeleriAyarla();

        // Arama sonucu değişince de düğmeler güncellensin
        private void viewButceler_RowCountChanged(object sender, EventArgs e) => DugmeleriAyarla();

        private void btnYeni_Click(object sender, EventArgs e) => DuzenlemeAc(null);

        private void btnDuzenle_Click(object sender, EventArgs e) => SeciliyiDuzenle();

        private void viewButceler_RowClick(object sender, RowClickEventArgs e)
        {
            // Satıra çift tıklamak da düzenlemeyi açar
            if (e.Clicks == 2)
                SeciliyiDuzenle();
        }

        private void SeciliyiDuzenle()
        {
            ButceSatiri? satir = SeciliSatir();
            if (satir != null)
                DuzenlemeAc(satir.Id);
        }

        private void DuzenlemeAc(int? butceId)
        {
            using var form = new ButceDuzenleForm(_db, _ay, butceId);
            if (form.ShowDialog(this) == DialogResult.OK)
                ListeyiYenile();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            ButceSatiri? satir = SeciliSatir();
            if (satir == null)
                return;

            DialogResult cevap = XtraMessageBox.Show(
                $"\"{satir.Kategori}\" bütçesi silinsin mi? İşlemler silinmez.",
                "Bütçeyi Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes)
                return;

            try
            {
                _butceler.Sil(satir.Id);
            }
            catch (Exception hata)
            {
                HataGoster("Bütçe silinemedi: " + hata.Message);
            }

            ListeyiYenile();
        }

        // Kullanım sütununda yüzdeye göre dolan bir çubuk gösterir, %100 ve üstü tam doludur
        private void KullanimCubuguEkle()
        {
            var cubuk = new FormatConditionRuleDataBar
            {
                MinimumType = FormatConditionValueType.Number,
                Minimum = 0,
                MaximumType = FormatConditionValueType.Number,
                Maximum = 100,
                PredefinedName = "Blue"
            };

            viewButceler.FormatRules.Add(new GridFormatRule { Column = colKullanimYuzdesi, Rule = cubuk });
        }

        // Aşılan bütçenin satırı kırmızı yazılır
        private void viewButceler_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (viewButceler.GetRow(e.RowHandle) is ButceSatiri { Asildi: true })
                e.Appearance.ForeColor = Tema.GiderRengi;
        }

        private void HataGoster(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Bütçe Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
