namespace ButceTakip.UI
{
    partial class ButceDuzenleForm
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
            this.lblKategori = new DevExpress.XtraEditors.LabelControl();
            this.lblLimit = new DevExpress.XtraEditors.LabelControl();
            this.cmbKategori = new DevExpress.XtraEditors.LookUpEdit();
            this.spnLimit = new DevExpress.XtraEditors.SpinEdit();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.cmbKategori.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnLimit.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblKategori
            // 
            this.lblKategori.Location = new System.Drawing.Point(20, 26);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Text = "Kategori";
            // 
            // lblLimit
            // 
            this.lblLimit.Location = new System.Drawing.Point(20, 66);
            this.lblLimit.Name = "lblLimit";
            this.lblLimit.Text = "Aylık limit (TL)";
            // 
            // cmbKategori
            // 
            this.cmbKategori.Location = new System.Drawing.Point(140, 20);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbKategori.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Ad")});
            this.cmbKategori.Properties.DisplayMember = "Ad";
            this.cmbKategori.Properties.NullText = "Kategori seçin";
            this.cmbKategori.Properties.ShowFooter = false;
            this.cmbKategori.Properties.ShowHeader = false;
            this.cmbKategori.Properties.ValueMember = "Id";
            this.cmbKategori.Size = new System.Drawing.Size(260, 28);
            this.cmbKategori.TabIndex = 0;
            // 
            // spnLimit
            // 
            this.spnLimit.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            this.spnLimit.Location = new System.Drawing.Point(140, 60);
            this.spnLimit.Name = "spnLimit";
            this.spnLimit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnLimit.Properties.DisplayFormat.FormatString = "n2";
            this.spnLimit.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnLimit.Properties.EditFormat.FormatString = "n2";
            this.spnLimit.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnLimit.Properties.MaskSettings.Set("mask", "###,###,##0.00");
            this.spnLimit.Properties.MaxValue = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.spnLimit.Size = new System.Drawing.Size(260, 28);
            this.spnLimit.TabIndex = 1;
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
            // ButceDuzenleForm
            // 
            this.AcceptButton = this.btnKaydet;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(422, 160);
            this.Controls.Add(this.lblKategori);
            this.Controls.Add(this.lblLimit);
            this.Controls.Add(this.cmbKategori);
            this.Controls.Add(this.spnLimit);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnIptal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ButceDuzenleForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bütçe";
            this.Load += new System.EventHandler(this.ButceDuzenleForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cmbKategori.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnLimit.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblKategori;
        private DevExpress.XtraEditors.LabelControl lblLimit;
        private DevExpress.XtraEditors.LookUpEdit cmbKategori;
        private DevExpress.XtraEditors.SpinEdit spnLimit;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
