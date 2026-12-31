namespace ButceTakip.UI
{
    partial class ButcelerForm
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
            this.gridButceler = new DevExpress.XtraGrid.GridControl();
            this.viewButceler = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colKategori = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLimit = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colHarcanan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKalan = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKullanimYuzdesi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDurum = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridButceler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewButceler)).BeginInit();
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
            this.pnlUst.Size = new System.Drawing.Size(780, 52);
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
            // gridButceler
            // 
            this.gridButceler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridButceler.Location = new System.Drawing.Point(0, 52);
            this.gridButceler.MainView = this.viewButceler;
            this.gridButceler.Name = "gridButceler";
            this.gridButceler.Size = new System.Drawing.Size(780, 368);
            this.gridButceler.TabIndex = 1;
            this.gridButceler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewButceler });
            // 
            // viewButceler
            // 
            this.viewButceler.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                this.colKategori,
                this.colLimit,
                this.colHarcanan,
                this.colKalan,
                this.colKullanimYuzdesi,
                this.colDurum});
            this.viewButceler.GridControl = this.gridButceler;
            this.viewButceler.Name = "viewButceler";
            this.viewButceler.OptionsBehavior.Editable = false;
            this.viewButceler.OptionsFind.AlwaysVisible = true;
            this.viewButceler.OptionsFind.FindNullPrompt = "Ara...";
            this.viewButceler.OptionsFind.ShowClearButton = false;
            this.viewButceler.OptionsFind.ShowCloseButton = false;
            this.viewButceler.OptionsFind.ShowFindButton = false;
            this.viewButceler.OptionsMenu.EnableColumnMenu = false;
            this.viewButceler.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewButceler.OptionsView.ShowGroupPanel = false;
            this.viewButceler.OptionsView.EnableAppearanceEvenRow = true;
            this.viewButceler.RowHeight = 30;
            this.viewButceler.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.viewButceler_FocusedRowChanged);
            this.viewButceler.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.viewButceler_RowClick);
            this.viewButceler.RowCellStyle += new DevExpress.XtraGrid.Views.Grid.RowCellStyleEventHandler(this.viewButceler_RowCellStyle);
            this.viewButceler.RowCountChanged += new System.EventHandler(this.viewButceler_RowCountChanged);
            // 
            // colKategori
            // 
            this.colKategori.Caption = "Kategori";
            this.colKategori.FieldName = "Kategori";
            this.colKategori.Name = "colKategori";
            this.colKategori.Visible = true;
            this.colKategori.VisibleIndex = 0;
            this.colKategori.Width = 180;
            // 
            // colLimit
            // 
            this.colLimit.AppearanceCell.Options.UseTextOptions = true;
            this.colLimit.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colLimit.Caption = "Limit";
            this.colLimit.DisplayFormat.FormatString = "{0:n2} TL";
            this.colLimit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colLimit.FieldName = "Limit";
            this.colLimit.Name = "colLimit";
            this.colLimit.Visible = true;
            this.colLimit.VisibleIndex = 1;
            this.colLimit.Width = 120;
            // 
            // colHarcanan
            // 
            this.colHarcanan.AppearanceCell.Options.UseTextOptions = true;
            this.colHarcanan.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colHarcanan.Caption = "Harcanan";
            this.colHarcanan.DisplayFormat.FormatString = "{0:n2} TL";
            this.colHarcanan.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colHarcanan.FieldName = "Harcanan";
            this.colHarcanan.Name = "colHarcanan";
            this.colHarcanan.Visible = true;
            this.colHarcanan.VisibleIndex = 2;
            this.colHarcanan.Width = 120;
            // 
            // colKalan
            // 
            this.colKalan.AppearanceCell.Options.UseTextOptions = true;
            this.colKalan.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colKalan.Caption = "Kalan";
            this.colKalan.DisplayFormat.FormatString = "{0:n2} TL";
            this.colKalan.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colKalan.FieldName = "Kalan";
            this.colKalan.Name = "colKalan";
            this.colKalan.Visible = true;
            this.colKalan.VisibleIndex = 3;
            this.colKalan.Width = 120;
            // 
            // colKullanimYuzdesi
            // 
            this.colKullanimYuzdesi.AppearanceCell.Options.UseTextOptions = true;
            this.colKullanimYuzdesi.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colKullanimYuzdesi.Caption = "Kullanım";
            this.colKullanimYuzdesi.DisplayFormat.FormatString = "%{0:n1}";
            this.colKullanimYuzdesi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colKullanimYuzdesi.FieldName = "KullanimYuzdesi";
            this.colKullanimYuzdesi.Name = "colKullanimYuzdesi";
            this.colKullanimYuzdesi.Visible = true;
            this.colKullanimYuzdesi.VisibleIndex = 4;
            this.colKullanimYuzdesi.Width = 140;
            // 
            // colDurum
            // 
            this.colDurum.Caption = "Durum";
            this.colDurum.FieldName = "Durum";
            this.colDurum.Name = "colDurum";
            this.colDurum.Visible = true;
            this.colDurum.VisibleIndex = 5;
            this.colDurum.Width = 110;
            // 
            // ButcelerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 420);
            this.Controls.Add(this.gridButceler);
            this.Controls.Add(this.pnlUst);
            this.MinimumSize = new System.Drawing.Size(650, 300);
            this.Name = "ButcelerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bütçeler";
            this.Load += new System.EventHandler(this.ButcelerForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridButceler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewButceler)).EndInit();
            this.pnlUst.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraGrid.GridControl gridButceler;
        private DevExpress.XtraGrid.Views.Grid.GridView viewButceler;
        private DevExpress.XtraGrid.Columns.GridColumn colKategori;
        private DevExpress.XtraGrid.Columns.GridColumn colLimit;
        private DevExpress.XtraGrid.Columns.GridColumn colHarcanan;
        private DevExpress.XtraGrid.Columns.GridColumn colKalan;
        private DevExpress.XtraGrid.Columns.GridColumn colKullanimYuzdesi;
        private DevExpress.XtraGrid.Columns.GridColumn colDurum;
    }
}
