namespace ButceTakip.UI
{
    partial class HesaplarForm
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
            this.gridHesaplar = new DevExpress.XtraGrid.GridControl();
            this.viewHesaplar = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colAd = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colBaslangicBakiyesi = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colGuncelBakiye = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridHesaplar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewHesaplar)).BeginInit();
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
            this.pnlUst.Size = new System.Drawing.Size(650, 52);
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
            // gridHesaplar
            // 
            this.gridHesaplar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHesaplar.Location = new System.Drawing.Point(0, 52);
            this.gridHesaplar.MainView = this.viewHesaplar;
            this.gridHesaplar.Name = "gridHesaplar";
            this.gridHesaplar.Size = new System.Drawing.Size(650, 368);
            this.gridHesaplar.TabIndex = 1;
            this.gridHesaplar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { this.viewHesaplar });
            // 
            // viewHesaplar
            // 
            this.viewHesaplar.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
                this.colAd,
                this.colBaslangicBakiyesi,
                this.colGuncelBakiye});
            this.viewHesaplar.GridControl = this.gridHesaplar;
            this.viewHesaplar.Name = "viewHesaplar";
            this.viewHesaplar.OptionsBehavior.Editable = false;
            this.viewHesaplar.OptionsFind.AlwaysVisible = true;
            this.viewHesaplar.OptionsFind.FindNullPrompt = "Ara...";
            this.viewHesaplar.OptionsFind.ShowClearButton = false;
            this.viewHesaplar.OptionsFind.ShowCloseButton = false;
            this.viewHesaplar.OptionsFind.ShowFindButton = false;
            this.viewHesaplar.OptionsMenu.EnableColumnMenu = false;
            this.viewHesaplar.OptionsMenu.EnableFooterMenu = false;
            this.viewHesaplar.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.viewHesaplar.OptionsView.ShowFooter = true;
            this.viewHesaplar.OptionsView.ShowGroupPanel = false;
            this.viewHesaplar.OptionsView.EnableAppearanceEvenRow = true;
            this.viewHesaplar.RowHeight = 30;
            this.viewHesaplar.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.viewHesaplar_FocusedRowChanged);
            this.viewHesaplar.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.viewHesaplar_RowClick);
            this.viewHesaplar.RowCountChanged += new System.EventHandler(this.viewHesaplar_RowCountChanged);
            // 
            // colAd
            // 
            this.colAd.Caption = "Hesap";
            this.colAd.FieldName = "Ad";
            this.colAd.Name = "colAd";
            this.colAd.Visible = true;
            this.colAd.VisibleIndex = 0;
            this.colAd.Width = 240;
            // 
            // colBaslangicBakiyesi
            // 
            this.colBaslangicBakiyesi.Caption = "Başlangıç bakiyesi";
            this.colBaslangicBakiyesi.DisplayFormat.FormatString = "{0:n2} TL";
            this.colBaslangicBakiyesi.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colBaslangicBakiyesi.FieldName = "BaslangicBakiyesi";
            this.colBaslangicBakiyesi.Name = "colBaslangicBakiyesi";
            this.colBaslangicBakiyesi.Visible = true;
            this.colBaslangicBakiyesi.VisibleIndex = 1;
            this.colBaslangicBakiyesi.Width = 170;
            // 
            // colGuncelBakiye
            // 
            this.colGuncelBakiye.Caption = "Güncel bakiye";
            this.colGuncelBakiye.DisplayFormat.FormatString = "{0:n2} TL";
            this.colGuncelBakiye.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colGuncelBakiye.FieldName = "GuncelBakiye";
            this.colGuncelBakiye.Name = "colGuncelBakiye";
            this.colGuncelBakiye.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
                new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "GuncelBakiye", "Toplam: {0:n2} TL")});
            this.colGuncelBakiye.Visible = true;
            this.colGuncelBakiye.VisibleIndex = 2;
            this.colGuncelBakiye.Width = 200;
            // 
            // HesaplarForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 420);
            this.Controls.Add(this.gridHesaplar);
            this.Controls.Add(this.pnlUst);
            this.MinimumSize = new System.Drawing.Size(450, 300);
            this.Name = "HesaplarForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hesaplar";
            this.Load += new System.EventHandler(this.HesaplarForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridHesaplar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewHesaplar)).EndInit();
            this.pnlUst.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.SimpleButton btnYeni;
        private DevExpress.XtraEditors.SimpleButton btnDuzenle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraGrid.GridControl gridHesaplar;
        private DevExpress.XtraGrid.Views.Grid.GridView viewHesaplar;
        private DevExpress.XtraGrid.Columns.GridColumn colAd;
        private DevExpress.XtraGrid.Columns.GridColumn colBaslangicBakiyesi;
        private DevExpress.XtraGrid.Columns.GridColumn colGuncelBakiye;
    }
}
