namespace ButceTakip.UI
{
    partial class IslemDuzenleForm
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
            this.lblTarih = new DevExpress.XtraEditors.LabelControl();
            this.lblAciklama = new DevExpress.XtraEditors.LabelControl();
            this.lblKategori = new DevExpress.XtraEditors.LabelControl();
            this.lblHesap = new DevExpress.XtraEditors.LabelControl();
            this.lblTutar = new DevExpress.XtraEditors.LabelControl();
            this.lblOneri = new DevExpress.XtraEditors.LabelControl();
            this.rdoTur = new DevExpress.XtraEditors.RadioGroup();
            this.dtTarih = new DevExpress.XtraEditors.DateEdit();
            this.txtAciklama = new DevExpress.XtraEditors.TextEdit();
            this.cmbKategori = new DevExpress.XtraEditors.LookUpEdit();
            this.cmbHesap = new DevExpress.XtraEditors.LookUpEdit();
            this.spnTutar = new DevExpress.XtraEditors.SpinEdit();
            this.btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            this.btnIptal = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.rdoTur.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTarih.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTarih.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAciklama.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbKategori.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbHesap.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnTutar.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTur
            // 
            this.lblTur.Location = new System.Drawing.Point(20, 24);
            this.lblTur.Name = "lblTur";
            this.lblTur.Text = "Tür";
            // 
            // lblTarih
            // 
            this.lblTarih.Location = new System.Drawing.Point(20, 66);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Text = "Tarih";
            // 
            // lblAciklama
            // 
            this.lblAciklama.Location = new System.Drawing.Point(20, 106);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Text = "Açıklama";
            // 
            // lblKategori
            // 
            this.lblKategori.Location = new System.Drawing.Point(20, 146);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Text = "Kategori";
            // 
            // lblHesap
            // 
            this.lblHesap.Location = new System.Drawing.Point(20, 206);
            this.lblHesap.Name = "lblHesap";
            this.lblHesap.Text = "Hesap";
            // 
            // lblTutar
            // 
            this.lblTutar.Location = new System.Drawing.Point(20, 246);
            this.lblTutar.Name = "lblTutar";
            this.lblTutar.Text = "Tutar (TL)";
            // 
            // lblOneri
            // 
            this.lblOneri.Location = new System.Drawing.Point(112, 172);
            this.lblOneri.Name = "lblOneri";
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
            this.rdoTur.EditValueChanged += new System.EventHandler(this.rdoTur_EditValueChanged);
            // 
            // dtTarih
            // 
            this.dtTarih.EditValue = null;
            this.dtTarih.Location = new System.Drawing.Point(110, 60);
            this.dtTarih.Name = "dtTarih";
            this.dtTarih.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.dtTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dtTarih.Size = new System.Drawing.Size(260, 28);
            this.dtTarih.TabIndex = 1;
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(110, 100);
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Properties.MaxLength = 200;
            this.txtAciklama.Size = new System.Drawing.Size(260, 28);
            this.txtAciklama.TabIndex = 2;
            this.txtAciklama.Leave += new System.EventHandler(this.txtAciklama_Leave);
            // 
            // cmbKategori
            // 
            this.cmbKategori.Location = new System.Drawing.Point(110, 140);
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
            this.cmbKategori.TabIndex = 3;
            // 
            // cmbHesap
            // 
            this.cmbHesap.Location = new System.Drawing.Point(110, 200);
            this.cmbHesap.Name = "cmbHesap";
            this.cmbHesap.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cmbHesap.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
                new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Ad", "Ad")});
            this.cmbHesap.Properties.DisplayMember = "Ad";
            this.cmbHesap.Properties.NullText = "Hesap seçin";
            this.cmbHesap.Properties.ShowFooter = false;
            this.cmbHesap.Properties.ShowHeader = false;
            this.cmbHesap.Properties.ValueMember = "Id";
            this.cmbHesap.Size = new System.Drawing.Size(260, 28);
            this.cmbHesap.TabIndex = 4;
            // 
            // spnTutar
            // 
            this.spnTutar.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            this.spnTutar.Location = new System.Drawing.Point(110, 240);
            this.spnTutar.Name = "spnTutar";
            this.spnTutar.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
                new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnTutar.Properties.DisplayFormat.FormatString = "n2";
            this.spnTutar.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnTutar.Properties.EditFormat.FormatString = "n2";
            this.spnTutar.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.spnTutar.Properties.MaskSettings.Set("mask", "###,###,##0.00");
            this.spnTutar.Properties.MaxValue = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.spnTutar.Size = new System.Drawing.Size(260, 28);
            this.spnTutar.TabIndex = 5;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(154, 290);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(105, 34);
            this.btnKaydet.TabIndex = 6;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnIptal
            // 
            this.btnIptal.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnIptal.Location = new System.Drawing.Point(265, 290);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(105, 34);
            this.btnIptal.TabIndex = 7;
            this.btnIptal.Text = "İptal";
            // 
            // IslemDuzenleForm
            // 
            this.AcceptButton = this.btnKaydet;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(392, 342);
            this.Controls.Add(this.lblTur);
            this.Controls.Add(this.lblTarih);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.lblKategori);
            this.Controls.Add(this.lblHesap);
            this.Controls.Add(this.lblTutar);
            this.Controls.Add(this.lblOneri);
            this.Controls.Add(this.rdoTur);
            this.Controls.Add(this.dtTarih);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.cmbKategori);
            this.Controls.Add(this.cmbHesap);
            this.Controls.Add(this.spnTutar);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnIptal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "IslemDuzenleForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "İşlem";
            this.Load += new System.EventHandler(this.IslemDuzenleForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.rdoTur.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTarih.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtTarih.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtAciklama.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbKategori.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmbHesap.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnTutar.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblTur;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.LabelControl lblAciklama;
        private DevExpress.XtraEditors.LabelControl lblKategori;
        private DevExpress.XtraEditors.LabelControl lblHesap;
        private DevExpress.XtraEditors.LabelControl lblTutar;
        private DevExpress.XtraEditors.LabelControl lblOneri;
        private DevExpress.XtraEditors.RadioGroup rdoTur;
        private DevExpress.XtraEditors.DateEdit dtTarih;
        private DevExpress.XtraEditors.TextEdit txtAciklama;
        private DevExpress.XtraEditors.LookUpEdit cmbKategori;
        private DevExpress.XtraEditors.LookUpEdit cmbHesap;
        private DevExpress.XtraEditors.SpinEdit spnTutar;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
        private DevExpress.XtraEditors.SimpleButton btnIptal;
    }
}
