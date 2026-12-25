using ButceTakip.Core;
using ButceTakip.Data;
using DevExpress.XtraEditors;

namespace ButceTakip.UI
{
    // Yeni hesap ekler veya var olanı düzenler
    public partial class HesapDuzenleForm : XtraForm
    {
        private readonly ButceDbContext _db;
        private readonly HesapRepository _hesaplar;
        private readonly HesapServisi _servis;

        // Düzenlenen hesabın numarası, yeni kayıtta null
        private readonly int? _hesapId;

        public HesapDuzenleForm(ButceDbContext db, int? hesapId)
        {
            InitializeComponent();

            _db = db;
            _hesapId = hesapId;
            _hesaplar = new HesapRepository(db);
            _servis = new HesapServisi(_hesaplar, new IslemRepository(db));
        }

        private void HesapDuzenleForm_Load(object sender, EventArgs e)
        {
            Text = _hesapId == null ? "Yeni Hesap" : "Hesabı Düzenle";
            if (_hesapId == null)
                return;

            try
            {
                Hesap hesap = HesabiGetir(_hesapId.Value);
                txtAd.Text = hesap.Ad;
                spnBakiye.Value = hesap.BaslangicBakiyesi;
            }
            catch (Exception hata)
            {
                HataGoster("Hesap açılamadı: " + hata.Message);
                DialogResult = DialogResult.Cancel;
            }
        }

        private Hesap HesabiGetir(int id) =>
            _hesaplar.Getir(id) ?? throw new InvalidOperationException("Düzenlenecek hesap bulunamadı.");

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
                HataGoster("Hesap kaydedilemedi: " + hata.Message);
            }
        }

        private void Kaydet()
        {
            if (_hesapId == null)
            {
                _servis.Ekle(new Hesap(txtAd.Text, spnBakiye.Value));
            }
            else
            {
                Hesap hesap = HesabiGetir(_hesapId.Value);
                hesap.Ad = txtAd.Text;
                hesap.BaslangicBakiyesi = spnBakiye.Value;
                _servis.Guncelle(hesap);
            }
        }

        private void HataGoster(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Bütçe Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
