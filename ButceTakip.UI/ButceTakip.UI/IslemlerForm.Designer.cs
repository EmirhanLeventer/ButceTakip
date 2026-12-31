namespace ButceTakip.UI
{
    partial class IslemlerForm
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
            this.pnlUst = new DevExpress.XtraEditors.PanelControl();
            this.btnYeni = new DevExpress.XtraEditors.SimpleButton();
            this.btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.gridIslemler = new DevExpress.XtraGrid.GridControl();
            this.viewIslemler = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colTarih = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTur = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAciklama = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKategori = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colHesap = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTutar = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridIslemler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewIslemler)).BeginInit();
            this.pnlUst.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlUst.Controls.Add(this.btnYeni);
            this.pnlUst.Controls.Add(this.btnDuzenle);
            this.pnlUst.Controls.Add(this.btnSil);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(850, 52);
            this.pnlUst.TabIndex = 0;
            // 
            // btnYeni
            // 
            this.btnYeni.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Actions_Add.svg";
            this.btnYeni.ImageOptions.SvgImageSize = new System.Drawing.Size(20, 20);
            this.btnYeni.Location = new System.Drawing.Point(12, 9);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(110, 34);
            this.btnYeni.TabIndex = 0;
            this.btnYeni.Text = "Yeni";
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);
            // 
            // btnDuzenle
            // 
            this.btnDuzenle.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Actions_Edit.svg";
            this.btnDuzenle.ImageOptions.SvgImageSize = new System.Drawing.Size(20, 20);
            this.btnDuzenle.Location = new System.Drawing.Point(128, 9);
            this.btnDuzenle.Name = "btnDuzenle";
            this.btnDuzenle.Size = new System.Drawing.Size(110, 34);
            this.btnDuzenle.TabIndex = 1;
            this.btnDuzenle.Text = "Düzenle";
            this.btnDuzenle.Click += new System.EventHandler(this.btnDuzenle_Click);
            // 
            // btnSil
            // 
            this.btnSil.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Actions_Delete.svg";
            this.btnSil.ImageOptions.SvgImageSize = new System.Drawing.Size(20, 20);
            this.btnSil.Location = new System.Drawing.Point(244, 9);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(110, 34);
            this.btnSil.TabIndex = 2;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // gridIslemler
            // 
            this.gridIslemler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridIslemler.Location = new System.Drawing.Point(0, 52);
            this.gridIslemler.MainView = this.viewIslemler;
            this.gridIslemler.Name = "gridIslemler";
            this.gridIslemler.Size = new System.Drawing.Size(850, 468);
            this.gridIslemler.TabIndex = 1;
            this.gridIslemler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewIslemler });
            // 
            // viewIslemler
            // 
            this.viewIslemler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                this.colTarih,
                this.colTur,
                this.colAciklama,
                this.colKategori,
                this.colHesap,
                this.colTutar});
            this.viewIslemler.GridControl = this.gridIslemler;
            this.viewIslemler.Name = "viewIslemler";
            this.viewIslemler.OptionsBehavior.Editable = false;
            this.viewIslemler.OptionsFind.AlwaysVisible = true;
            this.viewIslemler.OptionsFind.FindNullPrompt = "Ara...";
            this.viewIslemler.OptionsFind.ShowClearButton = false;
            this.viewIslemler.OptionsFind.ShowCloseButton = false;
            this.viewIslemler.OptionsFind.ShowFindButton = false;
            this.viewIslemler.OptionsMenu.EnableColumnMenu = false;
            this.viewIslemler.OptionsMenu.EnableFooterMenu = false;
            this.viewIslemler.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewIslemler.OptionsView.ShowFooter = true;
            this.viewIslemler.OptionsView.ShowGroupPanel = false;
            this.viewIslemler.OptionsView.EnableAppearanceEvenRow = true;
            this.viewIslemler.RowHeight = 30;
            this.viewIslemler.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.viewIslemler_FocusedRowChanged);
            this.viewIslemler.RowCellStyle += new DevExpress.XtraGrid.Views.Grid.RowCellStyleEventHandler(this.viewIslemler_RowCellStyle);
            this.viewIslemler.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.viewIslemler_RowClick);
            this.viewIslemler.RowCountChanged += new System.EventHandler(this.viewIslemler_RowCountChanged);
            // 
            // colTarih
            // 
            this.colTarih.Caption = "Tarih";
            this.colTarih.DisplayFormat.FormatString = "dd.MM.yyyy";
            this.colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colTarih.FieldName = "Tarih";
            this.colTarih.Name = "colTarih";
            this.colTarih.Visible = true;
            this.colTarih.VisibleIndex = 0;
            this.colTarih.Width = 90;
            // 
            // colTur
            // 
            this.colTur.Caption = "Tür";
            this.colTur.FieldName = "Tur";
            this.colTur.Name = "colTur";
            this.colTur.Visible = true;
            this.colTur.VisibleIndex = 1;
            this.colTur.Width = 70;
            // 
            // colAciklama
            // 
            this.colAciklama.Caption = "Açıklama";
            this.colAciklama.FieldName = "Aciklama";
            this.colAciklama.Name = "colAciklama";
            this.colAciklama.Visible = true;
            this.colAciklama.VisibleIndex = 2;
            this.colAciklama.Width = 260;
            // 
            // colKategori
            // 
            this.colKategori.Caption = "Kategori";
            this.colKategori.FieldName = "Kategori";
            this.colKategori.Name = "colKategori";
            this.colKategori.Visible = true;
            this.colKategori.VisibleIndex = 3;
            this.colKategori.Width = 120;
            // 
            // colHesap
            // 
            this.colHesap.Caption = "Hesap";
            this.colHesap.FieldName = "Hesap";
            this.colHesap.Name = "colHesap";
            this.colHesap.Visible = true;
            this.colHesap.VisibleIndex = 4;
            this.colHesap.Width = 110;
            // 
            // colTutar
            // 
            this.colTutar.Caption = "Tutar";
            this.colTutar.DisplayFormat.FormatString = "{0:n2} TL";
            this.colTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTutar.FieldName = "Tutar";
            this.colTutar.Name = "colTutar";
            this.colTutar.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
                new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "Tutar", "Net: {0:n2} TL")});
            this.colTutar.Visible = true;
            this.colTutar.VisibleIndex = 5;
            this.colTutar.Width = 130;
            // 
            // IslemlerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 520);
            this.Controls.Add(this.gridIslemler);
            this.Controls.Add(this.pnlUst);
            this.MinimumSize = new System.Drawing.Size(700, 400);
            this.Name = "IslemlerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "İşlemler";
            this.Load += new System.EventHandler(this.IslemlerForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridIslemler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewIslemler)).EndInit();
            this.pnlUst.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraGrid.GridControl gridIslemler;
        private DevExpress.XtraGrid.Views.Grid.GridView viewIslemler;
        private DevExpress.XtraGrid.Columns.GridColumn colTarih;
        private DevExpress.XtraGrid.Columns.GridColumn colTur;
        private DevExpress.XtraGrid.Columns.GridColumn colAciklama;
        private DevExpress.XtraGrid.Columns.GridColumn colKategori;
        private DevExpress.XtraGrid.Columns.GridColumn colHesap;
        private DevExpress.XtraGrid.Columns.GridColumn colTutar;
    }
}
