using ButceTakip.Data;
using DevExpress.XtraEditors;

namespace ButceTakip.UI
{
    // Gemini API anahtarını kaydeder veya siler
    public partial class AyarlarForm : XtraForm
    {
        private readonly AnahtarDeposu _depo;

        public AyarlarForm(AnahtarDeposu depo)
        {
            InitializeComponent();
            _depo = depo;
        }

        private void AyarlarForm_Load(object sender, EventArgs e) => DurumuGoster();

        // Anahtarın kendisi ekrana yazılmaz, sadece kayıtlı olup olmadığı söylenir
        private void DurumuGoster()
        {
            try
            {
                bool kayitli = _depo.Oku() != "";
                lblDurum.Text = kayitli
                    ? "Kayıtlı anahtar var, öneriler Gemini'den gelir."
                    : "Kayıtlı anahtar yok, program yedek önerilerle çalışır.";
                btnSil.Enabled = kayitli;
            }
            catch (Exception hata)
            {
                HataGoster("Ayarlar okunamadı: " + hata.Message);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                _depo.Kaydet(txtAnahtar.Text);
                txtAnahtar.Text = "";
                DurumuGoster();
                XtraMessageBox.Show("Anahtar kaydedildi.", "Ayarlar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException hata)
            {
                XtraMessageBox.Show(hata.Message, "Eksik veya Yanlış Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception hata)
            {
                HataGoster("Anahtar kaydedilemedi: " + hata.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            DialogResult cevap = XtraMessageBox.Show(
                "Kayıtlı API anahtarı silinsin mi?",
                "Anahtarı Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes)
                return;

            try
            {
                _depo.Sil();
            }
            catch (Exception hata)
            {
                HataGoster("Anahtar silinemedi: " + hata.Message);
            }

            DurumuGoster();
        }

        private void HataGoster(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Bütçe Takip", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
