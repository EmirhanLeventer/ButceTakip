using ButceTakip.Core;
using ButceTakip.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace ButceTakip.UI
{
    // Bütün işlemleri tabloda gösterir; ekleme, düzenleme ve silme buradan yapılır
    public partial class IslemlerForm : XtraForm
    {
        private readonly ButceDbContext _db;
        private readonly IslemRepository _islemler;
        private readonly IYapayZekaServisi _yapayZeka;

        public IslemlerForm(ButceDbContext db, IYapayZekaServisi yapayZeka)
        {
            InitializeComponent();

            _db = db;
            _islemler = new IslemRepository(db);
            _yapayZeka = yapayZeka;
        }

        private void IslemlerForm_Load(object sender, EventArgs e) => ListeyiYenile();

        private void ListeyiYenile()
        {
            try
            {
                _db.ChangeTracker.Clear();
                gridIslemler.DataSource = _islemler.Listele().Select(i => new IslemSatiri(i)).ToList();
            }
            catch (Exception hata)
            {
                HataGoster("İşlemler yüklenemedi: " + hata.Message);
            }

            DugmeleriAyarla();
        }

        // Tabloda seçili satır, seçim yoksa null
        private IslemSatiri? SeciliSatir() => viewIslemler.GetFocusedRow() as IslemSatiri;

        // Seçili işlem yoksa düzenleme ve silme kapalı olsun
        private void DugmeleriAyarla()
        {
            bool seciliVar = SeciliSatir() != null;
            btnDuzenle.Enabled = seciliVar;
            btnSil.Enabled = seciliVar;
        }

        private void viewIslemler_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e) =>
            DugmeleriAyarla();

        // Arama sonucu değişince de düğmeler güncellensin
        private void viewIslemler_RowCountChanged(object sender, EventArgs e) => DugmeleriAyarla();

        private void btnYeni_Click(object sender, EventArgs e) => DuzenlemeAc(null);

        private void btnDuzenle_Click(object sender, EventArgs e) => SeciliyiDuzenle();

        private void viewIslemler_RowClick(object sender, RowClickEventArgs e)
        {
            // Satıra çift tıklamak da düzenlemeyi açar
            if (e.Clicks == 2)
                SeciliyiDuzenle();
        }

        private void SeciliyiDuzenle()
        {
            IslemSatiri? satir = SeciliSatir();
            if (satir != null)
                DuzenlemeAc(satir.Id);
        }

        private void DuzenlemeAc(int? islemId)
        {
            using var form = new IslemDuzenleForm(_db, islemId, _yapayZeka);
            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            ListeyiYenile();

            // Düzenlenen işlem seçili kalsın, seçim listenin başına atlamasın
            if (islemId != null)
                viewIslemler.FocusedRowHandle = viewIslemler.LocateByValue(nameof(IslemSatiri.Id), islemId.Value);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            IslemSatiri? satir = SeciliSatir();
            if (satir == null)
                return;

            DialogResult cevap = XtraMessageBox.Show(
                $"\"{satir.Aciklama}\" işlemi silinsin mi?",
                "İşlemi Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes)
                return;

            try
            {
                _islemler.Sil(satir.Id);
            }
            catch (Exception hata)
            {
                HataGoster("İşlem silinemedi: " + hata.Message);
            }

            ListeyiYenile();
        }

        // Gelirler yeşil, giderler kırmızı yazılır
        private void viewIslemler_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column == colTutar && viewIslemler.GetRow(e.RowHandle) is IslemSatiri satir)
                e.Appearance.ForeColor = satir.Tutar > 0 ? Color.ForestGreen : Color.Firebrick;
        }

        private void HataGoster(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Bütçe Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
