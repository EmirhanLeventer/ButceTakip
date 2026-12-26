using ButceTakip.Core;
using ButceTakip.Data;
using DevExpress.XtraEditors;

namespace ButceTakip.UI
{
    // Seçili aya yeni bütçe ekler veya var olanın limitini değiştirir
    public partial class ButceDuzenleForm : XtraForm
    {
        private readonly ButceDbContext _db;
        private readonly ButceRepository _butceler;
        private readonly Repository<Kategori> _kategoriler;
        private readonly ButceKayitServisi _servis;
        private readonly DateTime _ay;

        // Düzenlenen bütçenin numarası, yeni kayıtta null
        private readonly int? _butceId;

        public ButceDuzenleForm(ButceDbContext db, DateTime ay, int? butceId)
        {
            InitializeComponent();

            _db = db;
            _ay = ay;
            _butceId = butceId;
            _butceler = new ButceRepository(db);
            _kategoriler = new Repository<Kategori>(db);
            _servis = new ButceKayitServisi(_butceler, _kategoriler);
        }

        private void ButceDuzenleForm_Load(object sender, EventArgs e)
        {
            Text = _butceId == null ? "Yeni Bütçe" : "Bütçeyi Düzenle";

            try
            {
                // Gelire limit konmaz, sadece gider kategorileri listelenir
                cmbKategori.Properties.DataSource = _kategoriler.Listele().Where(k => k.Tur == KategoriTuru.Gider).ToList();

                if (_butceId != null)
                {
                    Butce butce = ButceyiGetir(_butceId.Value);
                    cmbKategori.EditValue = butce.KategoriId;
                    cmbKategori.Enabled = false;
                    spnLimit.Value = butce.Limit;
                }
            }
            catch (Exception hata)
            {
                HataGoster("Bütçe açılamadı: " + hata.Message);
                DialogResult = DialogResult.Cancel;
            }
        }

        private Butce ButceyiGetir(int id) =>
            _butceler.Getir(id) ?? throw new InvalidOperationException("Düzenlenecek bütçe bulunamadı.");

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
                HataGoster("Bütçe kaydedilemedi: " + hata.Message);
            }
        }

        private void Kaydet()
        {
            if (_butceId == null)
            {
                int kategoriId = cmbKategori.EditValue as int? ?? 0;
                _servis.Ekle(new Butce(kategoriId, _ay.Year, _ay.Month, spnLimit.Value));
            }
            else
            {
                Butce butce = ButceyiGetir(_butceId.Value);
                butce.Limit = spnLimit.Value;
                _servis.Guncelle(butce);
            }
        }

        private void HataGoster(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Bütçe Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
