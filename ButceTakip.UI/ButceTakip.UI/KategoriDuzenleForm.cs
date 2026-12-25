using ButceTakip.Core;
using ButceTakip.Data;
using DevExpress.XtraEditors;

namespace ButceTakip.UI
{
    // Yeni kategori ekler veya var olanın adını değiştirir
    public partial class KategoriDuzenleForm : XtraForm
    {
        private readonly ButceDbContext _db;
        private readonly Repository<Kategori> _kategoriler;
        private readonly KategoriServisi _servis;

        // Düzenlenen kategorinin numarası, yeni kayıtta null
        private readonly int? _kategoriId;

        public KategoriDuzenleForm(ButceDbContext db, int? kategoriId)
        {
            InitializeComponent();

            _db = db;
            _kategoriId = kategoriId;
            _kategoriler = new Repository<Kategori>(db);
            _servis = new KategoriServisi(_kategoriler, new IslemRepository(db), new ButceRepository(db));
        }

        private void KategoriDuzenleForm_Load(object sender, EventArgs e)
        {
            Text = _kategoriId == null ? "Yeni Kategori" : "Kategoriyi Düzenle";
            if (_kategoriId == null)
                return;

            try
            {
                Kategori kategori = KategoriyiGetir(_kategoriId.Value);
                txtAd.Text = kategori.Ad;
                rdoTur.EditValue = kategori.Tur;

                // Tür değişirse eski gelirler gider kategorisinde kalabilir, bu yüzden kilitli
                rdoTur.Enabled = false;
            }
            catch (Exception hata)
            {
                HataGoster("Kategori açılamadı: " + hata.Message);
                DialogResult = DialogResult.Cancel;
            }
        }

        private Kategori KategoriyiGetir(int id) =>
            _kategoriler.Getir(id) ?? throw new InvalidOperationException("Düzenlenecek kategori bulunamadı.");

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                Kaydet();
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException hata)
            {
                // Kullanıcının düzeltebileceği hata: form açık kalır
                _db.ChangeTracker.Clear();
                XtraMessageBox.Show(hata.Message, "Eksik veya Yanlış Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception hata)
            {
                _db.ChangeTracker.Clear();
                HataGoster("Kategori kaydedilemedi: " + hata.Message);
            }
        }

        private void Kaydet()
        {
            if (_kategoriId == null)
            {
                _servis.Ekle(new Kategori(txtAd.Text, (KategoriTuru)rdoTur.EditValue));
            }
            else
            {
                Kategori kategori = KategoriyiGetir(_kategoriId.Value);
                kategori.Ad = txtAd.Text;
                _servis.Guncelle(kategori);
            }
        }

        private void HataGoster(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Bütçe Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
