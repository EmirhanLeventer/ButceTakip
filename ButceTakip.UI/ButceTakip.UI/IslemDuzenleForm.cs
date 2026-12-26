using ButceTakip.Core;
using ButceTakip.Data;
using DevExpress.XtraEditors;

namespace ButceTakip.UI
{
    // Yeni işlem ekler veya var olanı düzenler
    public partial class IslemDuzenleForm : XtraForm
    {
        private readonly ButceDbContext _db;
        private readonly IslemRepository _islemler;
        private readonly Repository<Kategori> _kategoriler;
        private readonly Repository<Hesap> _hesaplar;
        private readonly IslemServisi _servis;
        private readonly ButceServisi _butce;

        // Düzenlenen işlemin numarası, yeni kayıtta null
        private readonly int? _islemId;

        public IslemDuzenleForm(ButceDbContext db, int? islemId)
        {
            InitializeComponent();

            _db = db;
            _islemId = islemId;
            _islemler = new IslemRepository(db);
            _kategoriler = new Repository<Kategori>(db);
            _hesaplar = new Repository<Hesap>(db);
            _servis = new IslemServisi(_islemler, _kategoriler, _hesaplar);
            _butce = new ButceServisi(new ButceRepository(db), new OzetServisi(_islemler));
        }

        private bool GelirSecili => (KategoriTuru)rdoTur.EditValue == KategoriTuru.Gelir;

        private void IslemDuzenleForm_Load(object sender, EventArgs e)
        {
            try
            {
                List<Hesap> hesaplar = _hesaplar.Listele();
                cmbHesap.Properties.DataSource = hesaplar;

                if (_islemId == null)
                {
                    Text = "Yeni İşlem";
                    dtTarih.DateTime = DateTime.Today;
                    KategorileriDoldur();

                    // Tek hesap varsa seçili gelsin
                    if (hesaplar.Count == 1)
                        cmbHesap.EditValue = hesaplar[0].Id;
                }
                else
                {
                    Text = "İşlemi Düzenle";
                    IslemiGoster(_islemId.Value);
                }
            }
            catch (Exception hata)
            {
                HataGoster("İşlem açılamadı: " + hata.Message);
                DialogResult = DialogResult.Cancel;
            }
        }

        private void IslemiGoster(int id)
        {
            Islem islem = IslemiGetir(id);

            // Gelir nesnesi Gider'e çevrilemez, bu yüzden düzenlerken tür değiştirilemez
            rdoTur.EditValue = islem is Gelir ? KategoriTuru.Gelir : KategoriTuru.Gider;
            rdoTur.Enabled = false;
            KategorileriDoldur();

            dtTarih.DateTime = islem.Tarih;
            txtAciklama.Text = islem.Aciklama;
            cmbKategori.EditValue = islem.KategoriId;
            cmbHesap.EditValue = islem.HesapId;
            spnTutar.Value = islem.Tutar;
        }

        private Islem IslemiGetir(int id) =>
            _islemler.Getir(id) ?? throw new InvalidOperationException("Düzenlenecek işlem bulunamadı.");

        private void rdoTur_EditValueChanged(object sender, EventArgs e)
        {
            // Form açılırken veritabanı henüz verilmemiş olur
            if (_db != null)
                KategorileriDoldur();
        }

        // Gelir seçiliyse gelir, gider seçiliyse gider kategorilerini listeler
        private void KategorileriDoldur()
        {
            KategoriTuru tur = GelirSecili ? KategoriTuru.Gelir : KategoriTuru.Gider;
            cmbKategori.Properties.DataSource = _kategoriler.Listele().Where(k => k.Tur == tur).ToList();
            cmbKategori.EditValue = null;
        }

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
                HataGoster("İşlem kaydedilemedi: " + hata.Message);
            }

            // Buraya gelindiğinde kayıt bitti, sadece giderler bütçeyi etkiler
            if (DialogResult == DialogResult.OK && !GelirSecili)
                ButceyiKontrolEt();
        }

        // Kaydedilen giderin kategorisinde limit aşıldıysa kullanıcıyı uyarır
        private void ButceyiKontrolEt()
        {
            try
            {
                int kategoriId = (int)cmbKategori.EditValue;
                DateTime tarih = dtTarih.DateTime;

                ButceDurumu? asilan = _butce.AsilanlariGetir(tarih.Year, tarih.Month)
                    .FirstOrDefault(d => d.KategoriId == kategoriId);
                if (asilan == null)
                    return;

                XtraMessageBox.Show(
                    $"İşlem kaydedildi, ama \"{asilan.KategoriAdi}\" bütçesi aşıldı.\n\n" +
                    $"Limit: {ParaBicimi.Yaz(asilan.Limit)}\n" +
                    $"Harcanan: {ParaBicimi.Yaz(asilan.Harcanan)}\n" +
                    $"Aşan tutar: {ParaBicimi.Yaz(-asilan.Kalan)}",
                    "Bütçe Aşıldı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception hata)
            {
                HataGoster("İşlem kaydedildi, ama bütçe kontrol edilemedi: " + hata.Message);
            }
        }

        private void Kaydet()
        {
            DateTime tarih = dtTarih.DateTime.Date;
            int kategoriId = cmbKategori.EditValue as int? ?? 0;
            int hesapId = cmbHesap.EditValue as int? ?? 0;

            if (_islemId == null)
            {
                Islem yeni = GelirSecili
                    ? new Gelir(spnTutar.Value, txtAciklama.Text, tarih)
                    : new Gider(spnTutar.Value, txtAciklama.Text, tarih);
                yeni.KategoriId = kategoriId;
                yeni.HesapId = hesapId;
                _servis.Ekle(yeni);
            }
            else
            {
                Islem islem = IslemiGetir(_islemId.Value);
                islem.Tutar = spnTutar.Value;
                islem.Aciklama = txtAciklama.Text;
                islem.Tarih = tarih;
                islem.KategoriId = kategoriId;
                islem.HesapId = hesapId;
                _servis.Guncelle(islem);
            }
        }

        private void HataGoster(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Bütçe Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
