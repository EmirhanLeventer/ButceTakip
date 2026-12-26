namespace ButceTakip.UI
{
    partial class AyarlarForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblDurum = new DevExpress.XtraEditors.LabelControl();
            this.lblAnahtar = new DevExpress.XtraEditors.LabelControl();
            this.txtAnahtar = new DevExpress.XtraEditors.TextEdit();
            this.lblAciklama = new DevExpress.XtraEditors.LabelControl();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnKapat = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtAnahtar.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDurum
            // 
            this.lblDurum.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDurum.Appearance.Options.UseFont = true;
            this.lblDurum.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblDurum.Location = new System.Drawing.Point(20, 18);
            this.lblDurum.Size = new System.Drawing.Size(440, 24);
            this.lblDurum.Name = "lblDurum";
            // 
            // lblAnahtar
            // 
            this.lblAnahtar.Location = new System.Drawing.Point(20, 60);
            this.lblAnahtar.Text = "Gemini API anahtarı";
            this.lblAnahtar.Name = "lblAnahtar";
            // 
            // txtAnahtar
            // 
            this.txtAnahtar.Location = new System.Drawing.Point(150, 54);
            this.txtAnahtar.Properties.MaxLength = 200;
            this.txtAnahtar.Properties.UseSystemPasswordChar = true;
            this.txtAnahtar.Size = new System.Drawing.Size(310, 28);
            this.txtAnahtar.TabIndex = 0;
            this.txtAnahtar.Name = "txtAnahtar";
            // 
            // lblAciklama
            // 
            this.lblAciklama.Appearance.Options.UseTextOptions = true;
            this.lblAciklama.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblAciklama.Location = new System.Drawing.Point(20, 96);
            this.lblAciklama.Size = new System.Drawing.Size(440, 96);
            this.lblAciklama.Text = "Anahtar sadece bu bilgisayarda, kullanıcı klasöründe şifresiz bir dosyada saklanır. Anahtar girilince kategori önerisi için işlem açıklaması, aylık analiz için ayın toplamları Google'a gönderilir. Anahtar aistudio.google.com adresinden alınır.";
            this.lblAciklama.Name = "lblAciklama";
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(133, 204);
            this.btnKaydet.Size = new System.Drawing.Size(105, 34);
            this.btnKaydet.TabIndex = 1;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            this.btnKaydet.Name = "btnKaydet";
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(244, 204);
            this.btnSil.Size = new System.Drawing.Size(105, 34);
            this.btnSil.TabIndex = 2;
            this.btnSil.Text = "Anahtarı Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            this.btnSil.Name = "btnSil";
            // 
            // btnKapat
            // 
            this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnKapat.Location = new System.Drawing.Point(355, 204);
            this.btnKapat.Size = new System.Drawing.Size(105, 34);
            this.btnKapat.TabIndex = 3;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.Name = "btnKapat";
            // 
            // AyarlarForm
            // 
            this.AcceptButton = this.btnKaydet;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new System.Drawing.Size(480, 256);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.lblAnahtar);
            this.Controls.Add(this.txtAnahtar);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKapat);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AyarlarForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ayarlar";
            this.Load += new System.EventHandler(this.AyarlarForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtAnahtar.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblDurum;
        private DevExpress.XtraEditors.LabelControl lblAnahtar;
        private DevExpress.XtraEditors.TextEdit txtAnahtar;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
    }
}
