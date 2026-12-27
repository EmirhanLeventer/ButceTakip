namespace ButceTakip.UI
{
    partial class AnaForm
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
            this.ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.btnOncekiAy = new DevExpress.XtraBars.BarButtonItem();
            this.btnBuAy = new DevExpress.XtraBars.BarButtonItem();
            this.btnSonrakiAy = new DevExpress.XtraBars.BarButtonItem();
            this.btnYenile = new DevExpress.XtraBars.BarButtonItem();
            this.btnIslemler = new DevExpress.XtraBars.BarButtonItem();
            this.btnKategoriler = new DevExpress.XtraBars.BarButtonItem();
            this.btnHesaplar = new DevExpress.XtraBars.BarButtonItem();
            this.btnButceler = new DevExpress.XtraBars.BarButtonItem();
            this.btnOzet = new DevExpress.XtraBars.BarButtonItem();
            this.btnAnaliz = new DevExpress.XtraBars.BarButtonItem();
            this.btnPdf = new DevExpress.XtraBars.BarButtonItem();
            this.btnAyarlar = new DevExpress.XtraBars.BarButtonItem();
            this.sayfaAna = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.grupAy = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.grupKayitlar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.grupRaporlar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.grupEkran = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.lblAy = new DevExpress.XtraEditors.LabelControl();
            this.tabloKartlar = new System.Windows.Forms.TableLayoutPanel();
            this.grpGelir = new DevExpress.XtraEditors.GroupControl();
            this.lblGelir = new DevExpress.XtraEditors.LabelControl();
            this.grpGider = new DevExpress.XtraEditors.GroupControl();
            this.lblGider = new DevExpress.XtraEditors.LabelControl();
            this.grpNet = new DevExpress.XtraEditors.GroupControl();
            this.lblNet = new DevExpress.XtraEditors.LabelControl();
            this.grpBakiye = new DevExpress.XtraEditors.GroupControl();
            this.lblBakiye = new DevExpress.XtraEditors.LabelControl();
            this.tabloListeler = new System.Windows.Forms.TableLayoutPanel();
            this.grpUyarilar = new DevExpress.XtraEditors.GroupControl();
            this.lstUyarilar = new DevExpress.XtraEditors.ListBoxControl();
            this.grpSonIslemler = new DevExpress.XtraEditors.GroupControl();
            this.lstSonIslemler = new DevExpress.XtraEditors.ListBoxControl();
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpGelir)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpGider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpNet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpBakiye)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpUyarilar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpSonIslemler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lstUyarilar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lstSonIslemler)).BeginInit();
            this.tabloKartlar.SuspendLayout();
            this.grpGelir.SuspendLayout();
            this.grpGider.SuspendLayout();
            this.grpNet.SuspendLayout();
            this.grpBakiye.SuspendLayout();
            this.grpUyarilar.SuspendLayout();
            this.grpSonIslemler.SuspendLayout();
            this.tabloListeler.SuspendLayout();
            this.SuspendLayout();
            // 
            // ribbon
            // 
            this.ribbon.ExpandCollapseItem.Id = 0;
            this.ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
                this.ribbon.ExpandCollapseItem,
                this.btnOncekiAy,
                this.btnBuAy,
                this.btnSonrakiAy,
                this.btnYenile,
                this.btnIslemler,
                this.btnKategoriler,
                this.btnHesaplar,
                this.btnButceler,
                this.btnOzet,
                this.btnAnaliz,
                this.btnPdf,
                this.btnAyarlar});
            this.ribbon.Location = new System.Drawing.Point(0, 0);
            this.ribbon.MaxItemId = 13;
            this.ribbon.Name = "ribbon";
            this.ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { this.sayfaAna });
            this.ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbon.ShowToolbarCustomizeItem = false;
            this.ribbon.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            this.ribbon.Size = new System.Drawing.Size(1000, 158);
            // 
            // btnOncekiAy
            // 
            this.btnOncekiAy.Caption = "Önceki Ay";
            this.btnOncekiAy.Id = 1;
            this.btnOncekiAy.ImageOptions.ImageUri.Uri = "SvgImages/Arrows/Prev.svg";
            this.btnOncekiAy.Name = "btnOncekiAy";
            this.btnOncekiAy.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnOncekiAy.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnOncekiAy_ItemClick);
            // 
            // btnBuAy
            // 
            this.btnBuAy.Caption = "Bu Ay";
            this.btnBuAy.Id = 2;
            this.btnBuAy.ImageOptions.ImageUri.Uri = "SvgImages/Scheduling/GoToToday.svg";
            this.btnBuAy.Name = "btnBuAy";
            this.btnBuAy.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnBuAy.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnBuAy_ItemClick);
            // 
            // btnSonrakiAy
            // 
            this.btnSonrakiAy.Caption = "Sonraki Ay";
            this.btnSonrakiAy.Id = 3;
            this.btnSonrakiAy.ImageOptions.ImageUri.Uri = "SvgImages/Arrows/Next.svg";
            this.btnSonrakiAy.Name = "btnSonrakiAy";
            this.btnSonrakiAy.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnSonrakiAy.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnSonrakiAy_ItemClick);
            // 
            // btnYenile
            // 
            this.btnYenile.Caption = "Yenile";
            this.btnYenile.Id = 4;
            this.btnYenile.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Actions_Refresh.svg";
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnYenile.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnYenile_ItemClick);
            // 
            // btnIslemler
            // 
            this.btnIslemler.Caption = "İşlemler";
            this.btnIslemler.Id = 5;
            this.btnIslemler.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Business_Money.svg";
            this.btnIslemler.Name = "btnIslemler";
            this.btnIslemler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnIslemler.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnIslemler_ItemClick);
            // 
            // btnKategoriler
            // 
            this.btnKategoriler.Caption = "Kategoriler";
            this.btnKategoriler.Id = 6;
            this.btnKategoriler.ImageOptions.ImageUri.Uri = "SvgImages/Business Objects/BO_Category.svg";
            this.btnKategoriler.Name = "btnKategoriler";
            this.btnKategoriler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnKategoriler.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnKategoriler_ItemClick);
            // 
            // btnHesaplar
            // 
            this.btnHesaplar.Caption = "Hesaplar";
            this.btnHesaplar.Id = 7;
            this.btnHesaplar.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Shopping_Wallet.svg";
            this.btnHesaplar.Name = "btnHesaplar";
            this.btnHesaplar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnHesaplar.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnHesaplar_ItemClick);
            // 
            // btnButceler
            // 
            this.btnButceler.Caption = "Bütçeler";
            this.btnButceler.Id = 8;
            this.btnButceler.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Business_Target.svg";
            this.btnButceler.Name = "btnButceler";
            this.btnButceler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnButceler.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnButceler_ItemClick);
            // 
            // btnOzet
            // 
            this.btnOzet.Caption = "Özet";
            this.btnOzet.Id = 9;
            this.btnOzet.ImageOptions.ImageUri.Uri = "SvgImages/Chart/ChartType_Bar.svg";
            this.btnOzet.Name = "btnOzet";
            this.btnOzet.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnOzet.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnOzet_ItemClick);
            // 
            // btnAnaliz
            // 
            this.btnAnaliz.Caption = "Analiz";
            this.btnAnaliz.Id = 10;
            this.btnAnaliz.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Business_Idea.svg";
            this.btnAnaliz.Name = "btnAnaliz";
            this.btnAnaliz.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnAnaliz.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnAnaliz_ItemClick);
            // 
            // btnPdf
            // 
            this.btnPdf.Caption = "PDF Rapor";
            this.btnPdf.Id = 12;
            this.btnPdf.ImageOptions.ImageUri.Uri = "SvgImages/Export/ExportToPDF.svg";
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnPdf.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnPdf_ItemClick);
            // 
            // btnAyarlar
            // 
            this.btnAyarlar.Caption = "Ayarlar";
            this.btnAyarlar.Id = 11;
            this.btnAyarlar.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Actions_Settings.svg";
            this.btnAyarlar.Name = "btnAyarlar";
            this.btnAyarlar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.btnAyarlar.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.btnAyarlar_ItemClick);
            // 
            // sayfaAna
            // 
            this.sayfaAna.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { this.grupAy, this.grupKayitlar, this.grupRaporlar, this.grupEkran });
            this.sayfaAna.Name = "sayfaAna";
            this.sayfaAna.Text = "Ana Sayfa";
            // 
            // grupAy
            // 
            this.grupAy.ItemLinks.Add(this.btnOncekiAy);
            this.grupAy.ItemLinks.Add(this.btnBuAy);
            this.grupAy.ItemLinks.Add(this.btnSonrakiAy);
            this.grupAy.Name = "grupAy";
            this.grupAy.Text = "Ay seçimi";
            // 
            // grupKayitlar
            // 
            this.grupKayitlar.ItemLinks.Add(this.btnIslemler);
            this.grupKayitlar.ItemLinks.Add(this.btnKategoriler);
            this.grupKayitlar.ItemLinks.Add(this.btnHesaplar);
            this.grupKayitlar.ItemLinks.Add(this.btnButceler);
            this.grupKayitlar.Name = "grupKayitlar";
            this.grupKayitlar.Text = "Kayıtlar";
            // 
            // grupRaporlar
            // 
            this.grupRaporlar.ItemLinks.Add(this.btnOzet);
            this.grupRaporlar.ItemLinks.Add(this.btnAnaliz);
            this.grupRaporlar.ItemLinks.Add(this.btnPdf);
            this.grupRaporlar.Name = "grupRaporlar";
            this.grupRaporlar.Text = "Raporlar";
            // 
            // grupEkran
            // 
            this.grupEkran.ItemLinks.Add(this.btnYenile);
            this.grupEkran.ItemLinks.Add(this.btnAyarlar);
            this.grupEkran.Name = "grupEkran";
            this.grupEkran.Text = "Program";
            // 
            // lblAy
            // 
            this.lblAy.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblAy.Appearance.Options.UseFont = true;
            this.lblAy.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblAy.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAy.Location = new System.Drawing.Point(0, 158);
            this.lblAy.Name = "lblAy";
            this.lblAy.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblAy.Size = new System.Drawing.Size(1000, 50);
            this.lblAy.TabIndex = 1;
            // 
            // tabloKartlar
            // 
            this.tabloKartlar.ColumnCount = 4;
            this.tabloKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tabloKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tabloKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tabloKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tabloKartlar.Controls.Add(this.grpGelir, 0, 0);
            this.tabloKartlar.Controls.Add(this.grpGider, 1, 0);
            this.tabloKartlar.Controls.Add(this.grpNet, 2, 0);
            this.tabloKartlar.Controls.Add(this.grpBakiye, 3, 0);
            this.tabloKartlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabloKartlar.Location = new System.Drawing.Point(0, 208);
            this.tabloKartlar.Name = "tabloKartlar";
            this.tabloKartlar.Padding = new System.Windows.Forms.Padding(8, 0, 8, 4);
            this.tabloKartlar.RowCount = 1;
            this.tabloKartlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabloKartlar.Size = new System.Drawing.Size(1000, 110);
            this.tabloKartlar.TabIndex = 2;
            // 
            // grpGelir
            // 
            this.grpGelir.Controls.Add(this.lblGelir);
            this.grpGelir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGelir.Name = "grpGelir";
            this.grpGelir.TabIndex = 0;
            this.grpGelir.Text = "Gelir";
            // 
            // lblGelir
            // 
            this.lblGelir.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblGelir.Appearance.Options.UseFont = true;
            this.lblGelir.Appearance.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblGelir.Appearance.Options.UseForeColor = true;
            this.lblGelir.Appearance.Options.UseTextOptions = true;
            this.lblGelir.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblGelir.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblGelir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGelir.Name = "lblGelir";
            this.lblGelir.TabIndex = 0;
            this.lblGelir.Text = "0,00 TL";
            // 
            // grpGider
            // 
            this.grpGider.Controls.Add(this.lblGider);
            this.grpGider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGider.Name = "grpGider";
            this.grpGider.TabIndex = 1;
            this.grpGider.Text = "Gider";
            // 
            // lblGider
            // 
            this.lblGider.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblGider.Appearance.Options.UseFont = true;
            this.lblGider.Appearance.ForeColor = System.Drawing.Color.Firebrick;
            this.lblGider.Appearance.Options.UseForeColor = true;
            this.lblGider.Appearance.Options.UseTextOptions = true;
            this.lblGider.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblGider.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblGider.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGider.Name = "lblGider";
            this.lblGider.TabIndex = 0;
            this.lblGider.Text = "0,00 TL";
            // 
            // grpNet
            // 
            this.grpNet.Controls.Add(this.lblNet);
            this.grpNet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpNet.Name = "grpNet";
            this.grpNet.TabIndex = 2;
            this.grpNet.Text = "Kalan (gelir - gider)";
            // 
            // lblNet
            // 
            this.lblNet.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblNet.Appearance.Options.UseFont = true;
            this.lblNet.Appearance.Options.UseTextOptions = true;
            this.lblNet.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblNet.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblNet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNet.Name = "lblNet";
            this.lblNet.TabIndex = 0;
            this.lblNet.Text = "0,00 TL";
            // 
            // grpBakiye
            // 
            this.grpBakiye.Controls.Add(this.lblBakiye);
            this.grpBakiye.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBakiye.Name = "grpBakiye";
            this.grpBakiye.TabIndex = 3;
            this.grpBakiye.Text = "Toplam bakiye (tüm hesaplar)";
            // 
            // lblBakiye
            // 
            this.lblBakiye.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBakiye.Appearance.Options.UseFont = true;
            this.lblBakiye.Appearance.Options.UseTextOptions = true;
            this.lblBakiye.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblBakiye.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBakiye.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBakiye.Name = "lblBakiye";
            this.lblBakiye.TabIndex = 0;
            this.lblBakiye.Text = "0,00 TL";
            // 
            // tabloListeler
            // 
            this.tabloListeler.ColumnCount = 2;
            this.tabloListeler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabloListeler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabloListeler.Controls.Add(this.grpUyarilar, 0, 0);
            this.tabloListeler.Controls.Add(this.grpSonIslemler, 1, 0);
            this.tabloListeler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabloListeler.Location = new System.Drawing.Point(0, 318);
            this.tabloListeler.Name = "tabloListeler";
            this.tabloListeler.Padding = new System.Windows.Forms.Padding(8, 0, 8, 4);
            this.tabloListeler.RowCount = 1;
            this.tabloListeler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabloListeler.Size = new System.Drawing.Size(1000, 282);
            this.tabloListeler.TabIndex = 3;
            // 
            // grpUyarilar
            // 
            this.grpUyarilar.Controls.Add(this.lstUyarilar);
            this.grpUyarilar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpUyarilar.Name = "grpUyarilar";
            this.grpUyarilar.TabIndex = 0;
            this.grpUyarilar.Text = "Bütçe uyarıları";
            // 
            // lstUyarilar
            // 
            this.lstUyarilar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstUyarilar.Name = "lstUyarilar";
            this.lstUyarilar.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lstUyarilar.TabIndex = 0;
            // 
            // grpSonIslemler
            // 
            this.grpSonIslemler.Controls.Add(this.lstSonIslemler);
            this.grpSonIslemler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpSonIslemler.Name = "grpSonIslemler";
            this.grpSonIslemler.TabIndex = 1;
            this.grpSonIslemler.Text = "Son işlemler";
            // 
            // lstSonIslemler
            // 
            this.lstSonIslemler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstSonIslemler.Name = "lstSonIslemler";
            this.lstSonIslemler.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lstSonIslemler.TabIndex = 0;
            // 
            // AnaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.tabloListeler);
            this.Controls.Add(this.tabloKartlar);
            this.Controls.Add(this.lblAy);
            this.Controls.Add(this.ribbon);
            this.MinimumSize = new System.Drawing.Size(900, 550);
            this.Name = "AnaForm";
            this.Ribbon = this.ribbon;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bütçe Takip";
            this.Load += new System.EventHandler(this.AnaForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpGelir)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpGider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpNet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpBakiye)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpUyarilar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpSonIslemler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lstUyarilar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lstSonIslemler)).EndInit();
            this.tabloKartlar.ResumeLayout(false);
            this.grpGelir.ResumeLayout(false);
            this.grpGider.ResumeLayout(false);
            this.grpNet.ResumeLayout(false);
            this.grpBakiye.ResumeLayout(false);
            this.grpUyarilar.ResumeLayout(false);
            this.grpSonIslemler.ResumeLayout(false);
            this.tabloListeler.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbon;
        private DevExpress.XtraBars.BarButtonItem btnOncekiAy;
        private DevExpress.XtraBars.BarButtonItem btnBuAy;
        private DevExpress.XtraBars.BarButtonItem btnSonrakiAy;
        private DevExpress.XtraBars.BarButtonItem btnYenile;
        private DevExpress.XtraBars.BarButtonItem btnIslemler;
        private DevExpress.XtraBars.BarButtonItem btnKategoriler;
        private DevExpress.XtraBars.BarButtonItem btnHesaplar;
        private DevExpress.XtraBars.BarButtonItem btnButceler;
        private DevExpress.XtraBars.BarButtonItem btnOzet;
        private DevExpress.XtraBars.BarButtonItem btnAnaliz;
        private DevExpress.XtraBars.BarButtonItem btnPdf;
        private DevExpress.XtraBars.BarButtonItem btnAyarlar;
        private DevExpress.XtraBars.Ribbon.RibbonPage sayfaAna;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grupAy;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grupKayitlar;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grupRaporlar;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grupEkran;
        private DevExpress.XtraEditors.LabelControl lblAy;
        private System.Windows.Forms.TableLayoutPanel tabloKartlar;
        private DevExpress.XtraEditors.GroupControl grpGelir;
        private DevExpress.XtraEditors.LabelControl lblGelir;
        private DevExpress.XtraEditors.GroupControl grpGider;
        private DevExpress.XtraEditors.LabelControl lblGider;
        private DevExpress.XtraEditors.GroupControl grpNet;
        private DevExpress.XtraEditors.LabelControl lblNet;
        private DevExpress.XtraEditors.GroupControl grpBakiye;
        private DevExpress.XtraEditors.LabelControl lblBakiye;
        private System.Windows.Forms.TableLayoutPanel tabloListeler;
        private DevExpress.XtraEditors.GroupControl grpUyarilar;
        private DevExpress.XtraEditors.ListBoxControl lstUyarilar;
        private DevExpress.XtraEditors.GroupControl grpSonIslemler;
        private DevExpress.XtraEditors.ListBoxControl lstSonIslemler;
    }
}
