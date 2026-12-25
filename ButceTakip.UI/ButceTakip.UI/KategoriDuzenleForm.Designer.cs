namespace ButceTakip.UI
{
    partial class KategoriDuzenleForm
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
            this.lblTur = new DevExpress.XtraEditors.LabelControl();
            this.lblAd = new DevExpress.XtraEditors.LabelControl();
            this.rdoTur = new DevExpress.XtraEditors.RadioGroup();
            this.txtAd = new DevExpress.XtraEditors.TextEdit();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.rdoTur.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTur
            // 
            this.lblTur.Location = new System.Drawing.Point(20, 24);
            this.lblTur.Name = "lblTur";
            this.lblTur.Text = "Tür";
            // 
            // lblAd
            // 
            this.lblAd.Location = new System.Drawing.Point(20, 66);
            this.lblAd.Name = "lblAd";
            this.lblAd.Text = "Kategori adı";
            // 
            // rdoTur
            // 
            this.rdoTur.EditValue = ButceTakip.Core.KategoriTuru.Gider;
            this.rdoTur.Location = new System.Drawing.Point(110, 14);
            this.rdoTur.Name = "rdoTur";
            this.rdoTur.Properties.Columns = 2;
            this.rdoTur.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
                new DevExpress.XtraEditors.Controls.RadioGroupItem(ButceTakip.Core.KategoriTuru.Gider, "Gider"),
                new DevExpress.XtraEditors.Controls.RadioGroupItem(ButceTakip.Core.KategoriTuru.Gelir, "Gelir")});
            this.rdoTur.Size = new System.Drawing.Size(260, 36);
            this.rdoTur.TabIndex = 0;
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(110, 60);
            this.txtAd.Name = "txtAd";
            this.txtAd.Properties.MaxLength = 50;
            this.txtAd.Size = new System.Drawing.Size(260, 28);
            this.txtAd.TabIndex = 1;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(154, 108);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(105, 34);
            this.btnKaydet.TabIndex = 2;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Location = new System.Drawing.Point(265, 108);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(105, 34);
            this.btnIptal.TabIndex = 3;
            this.btnIptal.Text = "İptal";
            // 
            // KategoriDuzenleForm
            // 
            this.AcceptButton = this.btnKaydet;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(392, 160);
            this.Controls.Add(this.lblTur);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.rdoTur);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnIptal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "KategoriDuzenleForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kategori";
            this.Load += new System.EventHandler(this.KategoriDuzenleForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.rdoTur.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblTur;
        private DevExpress.XtraEditors.LabelControl lblAd;
        private DevExpress.XtraEditors.RadioGroup rdoTur;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
