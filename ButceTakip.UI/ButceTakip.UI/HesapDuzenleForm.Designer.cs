namespace ButceTakip.UI
{
    partial class HesapDuzenleForm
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
            this.lblAd = new DevExpress.XtraEditors.LabelControl();
            this.lblBakiye = new DevExpress.XtraEditors.LabelControl();
            this.txtAd = new DevExpress.XtraEditors.TextEdit();
            this.spnBakiye = new DevExpress.XtraEditors.SpinEdit();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnBakiye.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAd
            // 
            this.lblAd.Location = new System.Drawing.Point(20, 26);
            this.lblAd.Name = "lblAd";
            this.lblAd.Text = "Hesap adı";
            // 
            // lblBakiye
            // 
            this.lblBakiye.Location = new System.Drawing.Point(20, 66);
            this.lblBakiye.Name = "lblBakiye";
            this.lblBakiye.Text = "Başlangıç bakiyesi (TL)";
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(140, 20);
            this.txtAd.Name = "txtAd";
            this.txtAd.Properties.MaxLength = 50;
            this.txtAd.Size = new System.Drawing.Size(260, 28);
            this.txtAd.TabIndex = 0;
            // 
            // spnBakiye
            // 
            this.spnBakiye.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            this.spnBakiye.Location = new System.Drawing.Point(140, 60);
            this.spnBakiye.Name = "spnBakiye";
            this.spnBakiye.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnBakiye.Properties.DisplayFormat.FormatString = "n2";
            this.spnBakiye.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnBakiye.Properties.EditFormat.FormatString = "n2";
            this.spnBakiye.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnBakiye.Properties.MaskSettings.Set("mask", "###,###,##0.00");
            this.spnBakiye.Properties.MaxValue = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.spnBakiye.Properties.MinValue = new decimal(new int[] { 1000000000, 0, 0, -2147483648 });
            this.spnBakiye.Size = new System.Drawing.Size(260, 28);
            this.spnBakiye.TabIndex = 1;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(184, 108);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(105, 34);
            this.btnKaydet.TabIndex = 2;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Location = new System.Drawing.Point(295, 108);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(105, 34);
            this.btnIptal.TabIndex = 3;
            this.btnIptal.Text = "İptal";
            // 
            // HesapDuzenleForm
            // 
            this.AcceptButton = this.btnKaydet;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(422, 160);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.lblBakiye);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.spnBakiye);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnIptal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HesapDuzenleForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hesap";
            this.Load += new System.EventHandler(this.HesapDuzenleForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnBakiye.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblAd;
        private DevExpress.XtraEditors.LabelControl lblBakiye;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.SpinEdit spnBakiye;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
