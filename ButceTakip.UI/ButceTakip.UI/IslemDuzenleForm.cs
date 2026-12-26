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
        private readonly IYapayZekaServisi _yapayZeka;

        // Düzenlenen işlemin numarası, yeni kayıtta null
        private readonly int? _islemId;

        // Kategori önerisi için en son sorulan açıklama ve gelen öneri
        private string _sorulanAciklama = "";
        private int? _onerilenId;

        public IslemDuzenleForm(ButceDbContext db, int? islemId, IYapayZekaServisi yapayZeka)
        {
            InitializeComponent();

            _db = db;
            _islemId = islemId;
            _yapayZeka = yapayZeka;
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

        private async void rdoTur_EditValueChanged(object sender, EventArgs e)
        {
            // Form açılırken veritabanı henüz verilmemiş olur
            if (_db == null)
                return;

            KategorileriDoldur();
            await KategoriOner();
        }

        // Açıklama yazılıp başka kutuya geçilince kategori önerilir
        private async void txtAciklama_Leave(object sender, EventArgs e) => await KategoriOner();

        private async Task KategoriOner()
        {
            string aciklama = txtAciklama.Text.Trim();

            // Kullanıcının kendi seçtiği kategoriye dokunulmaz, aynı açıklama iki kez sorulmaz
            if (aciklama == "" || aciklama == _sorulanAciklama || !SecimOneridenMi())
                return;

            _sorulanAciklama = aciklama;
            lblOneri.Text = "Kategori aranıyor...";
            var kategoriler = (List<Kategori>)cmbKategori.Properties.DataSource;

            Kategori? oneri = null;
            try
            {
                oneri = await _yapayZeka.KategoriOnerAsync(aciklama, kategoriler);
            }
            catch (Exception)
            {
                // Öneri gelmese de kullanıcı kategoriyi kendisi seçebilir
            }

            // Cevap beklenirken form kapanmış, açıklama veya tür değişmiş olabilir
            if (IsDisposed || aciklama != _sorulanAciklama || kategoriler != cmbKategori.Properties.DataSource)
                return;

            // Kullanıcı bu arada kendisi seçtiyse onun seçimi kalır
            if (!SecimOneridenMi())
            {
                lblOneri.Text = "";
                return;
            }

            _onerilenId = oneri?.Id;
            cmbKategori.EditValue = _onerilenId;
            lblOneri.Text = oneri == null
                ? "Öneri bulunamadı, kategoriyi seçin."
                : "Önerilen kategori, isterseniz değiştirin.";
        }

        // Kategori boşsa ya da son öneri duruyorsa true
        private bool SecimOneridenMi() => cmbKategori.EditValue as int? == _onerilenId;

        // Gelir seçiliyse gelir, gider seçiliyse gider kategorilerini listeler
        private void KategorileriDoldur()
        {
            KategoriTuru tur = GelirSecili ? KategoriTuru.Gelir : KategoriTuru.Gider;
            cmbKategori.Properties.DataSource = _kategoriler.Listele().Where(k => k.Tur == tur).ToList();
            cmbKategori.EditValue = null;

            // Liste değişti, eski öneri geçersiz
            _onerilenId = null;
            _sorulanAciklama = "";
            lblOneri.Text = "";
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
