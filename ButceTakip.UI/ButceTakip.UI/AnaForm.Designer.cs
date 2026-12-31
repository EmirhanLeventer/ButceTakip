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
            ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnOncekiAy = new DevExpress.XtraBars.BarButtonItem();
            btnBuAy = new DevExpress.XtraBars.BarButtonItem();
            btnSonrakiAy = new DevExpress.XtraBars.BarButtonItem();
            btnYenile = new DevExpress.XtraBars.BarButtonItem();
            btnIslemler = new DevExpress.XtraBars.BarButtonItem();
            btnKategoriler = new DevExpress.XtraBars.BarButtonItem();
            btnHesaplar = new DevExpress.XtraBars.BarButtonItem();
            btnButceler = new DevExpress.XtraBars.BarButtonItem();
            btnOzet = new DevExpress.XtraBars.BarButtonItem();
            btnAnaliz = new DevExpress.XtraBars.BarButtonItem();
            btnPdf = new DevExpress.XtraBars.BarButtonItem();
            btnAyarlar = new DevExpress.XtraBars.BarButtonItem();
            btnTema = new DevExpress.XtraBars.BarButtonItem();
            sayfaAna = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grupAy = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grupKayitlar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grupRaporlar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grupEkran = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            lblAy = new DevExpress.XtraEditors.LabelControl();
            tabloKartlar = new TableLayoutPanel();
            grpGelir = new DevExpress.XtraEditors.GroupControl();
            lblGelir = new DevExpress.XtraEditors.LabelControl();
            grpGider = new DevExpress.XtraEditors.GroupControl();
            lblGider = new DevExpress.XtraEditors.LabelControl();
            grpNet = new DevExpress.XtraEditors.GroupControl();
            lblNet = new DevExpress.XtraEditors.LabelControl();
            grpBakiye = new DevExpress.XtraEditors.GroupControl();
            lblBakiye = new DevExpress.XtraEditors.LabelControl();
            tabloListeler = new TableLayoutPanel();
            grpUyarilar = new DevExpress.XtraEditors.GroupControl();
            lstUyarilar = new DevExpress.XtraEditors.ListBoxControl();
            grpSonIslemler = new DevExpress.XtraEditors.GroupControl();
            lstSonIslemler = new DevExpress.XtraEditors.ListBoxControl();
            ((System.ComponentModel.ISupportInitialize)ribbon).BeginInit();
            tabloKartlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grpGelir).BeginInit();
            grpGelir.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grpGider).BeginInit();
            grpGider.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grpNet).BeginInit();
            grpNet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grpBakiye).BeginInit();
            grpBakiye.SuspendLayout();
            tabloListeler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grpUyarilar).BeginInit();
            grpUyarilar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lstUyarilar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpSonIslemler).BeginInit();
            grpSonIslemler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lstSonIslemler).BeginInit();
            SuspendLayout();
            // 
            // ribbon
            // 
            ribbon.ExpandCollapseItem.Id = 0;
            ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbon.ExpandCollapseItem, btnOncekiAy, btnBuAy, btnSonrakiAy, btnYenile, btnIslemler, btnKategoriler, btnHesaplar, btnButceler, btnOzet, btnAnaliz, btnPdf, btnAyarlar, btnTema });
            ribbon.Location = new Point(0, 0);
            ribbon.MaxItemId = 14;
            ribbon.Name = "ribbon";
            ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { sayfaAna });
            ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbon.ShowToolbarCustomizeItem = false;
            ribbon.Size = new Size(1000, 158);
            ribbon.Toolbar.ShowCustomizeItem = false;
            ribbon.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            // 
            // btnOncekiAy
            // 
            btnOncekiAy.Caption = "Önceki Ay";
            btnOncekiAy.Id = 1;
            btnOncekiAy.ImageOptions.ImageUri.Uri = "SvgImages/Arrows/Prev.svg";
            btnOncekiAy.Name = "btnOncekiAy";
            btnOncekiAy.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnOncekiAy.ItemClick += btnOncekiAy_ItemClick;
            // 
            // btnBuAy
            // 
            btnBuAy.Caption = "Bu Ay";
            btnBuAy.Id = 2;
            btnBuAy.ImageOptions.ImageUri.Uri = "SvgImages/Scheduling/GoToToday.svg";
            btnBuAy.Name = "btnBuAy";
            btnBuAy.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnBuAy.ItemClick += btnBuAy_ItemClick;
            // 
            // btnSonrakiAy
            // 
            btnSonrakiAy.Caption = "Sonraki Ay";
            btnSonrakiAy.Id = 3;
            btnSonrakiAy.ImageOptions.ImageUri.Uri = "SvgImages/Arrows/Next.svg";
            btnSonrakiAy.Name = "btnSonrakiAy";
            btnSonrakiAy.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnSonrakiAy.ItemClick += btnSonrakiAy_ItemClick;
            // 
            // btnYenile
            // 
            btnYenile.Caption = "Yenile";
            btnYenile.Id = 4;
            btnYenile.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Actions_Refresh.svg";
            btnYenile.Name = "btnYenile";
            btnYenile.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnYenile.ItemClick += btnYenile_ItemClick;
            // 
            // btnIslemler
            // 
            btnIslemler.Caption = "İşlemler";
            btnIslemler.Id = 5;
            btnIslemler.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Business_Money.svg";
            btnIslemler.Name = "btnIslemler";
            btnIslemler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnIslemler.ItemClick += btnIslemler_ItemClick;
            // 
            // btnKategoriler
            // 
            btnKategoriler.Caption = "Kategoriler";
            btnKategoriler.Id = 6;
            btnKategoriler.ImageOptions.ImageUri.Uri = "SvgImages/Business Objects/BO_Category.svg";
            btnKategoriler.Name = "btnKategoriler";
            btnKategoriler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnKategoriler.ItemClick += btnKategoriler_ItemClick;
            // 
            // btnHesaplar
            // 
            btnHesaplar.Caption = "Hesaplar";
            btnHesaplar.Id = 7;
            btnHesaplar.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Shopping_Wallet.svg";
            btnHesaplar.Name = "btnHesaplar";
            btnHesaplar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnHesaplar.ItemClick += btnHesaplar_ItemClick;
            // 
            // btnButceler
            // 
            btnButceler.Caption = "Bütçeler";
            btnButceler.Id = 8;
            btnButceler.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Business_Target.svg";
            btnButceler.Name = "btnButceler";
            btnButceler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnButceler.ItemClick += btnButceler_ItemClick;
            // 
            // btnOzet
            // 
            btnOzet.Caption = "Özet";
            btnOzet.Id = 9;
            btnOzet.ImageOptions.ImageUri.Uri = "SvgImages/Chart/ChartType_Bar.svg";
            btnOzet.Name = "btnOzet";
            btnOzet.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnOzet.ItemClick += btnOzet_ItemClick;
            // 
            // btnAnaliz
            // 
            btnAnaliz.Caption = "Analiz";
            btnAnaliz.Id = 10;
            btnAnaliz.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Business_Idea.svg";
            btnAnaliz.Name = "btnAnaliz";
            btnAnaliz.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnAnaliz.ItemClick += btnAnaliz_ItemClick;
            // 
            // btnPdf
            // 
            btnPdf.Caption = "PDF Rapor";
            btnPdf.Id = 12;
            btnPdf.ImageOptions.ImageUri.Uri = "SvgImages/Export/ExportToPDF.svg";
            btnPdf.Name = "btnPdf";
            btnPdf.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnPdf.ItemClick += btnPdf_ItemClick;
            // 
            // btnAyarlar
            // 
            btnAyarlar.Caption = "Ayarlar";
            btnAyarlar.Id = 11;
            btnAyarlar.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Actions_Settings.svg";
            btnAyarlar.Name = "btnAyarlar";
            btnAyarlar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnAyarlar.ItemClick += btnAyarlar_ItemClick;
            // 
            // btnTema
            // 
            btnTema.Caption = "Koyu / Açık";
            btnTema.Id = 13;
            btnTema.ImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Weather_Moon.svg";
            btnTema.Name = "btnTema";
            btnTema.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnTema.ItemClick += btnTema_ItemClick;
            // 
            // sayfaAna
            // 
            sayfaAna.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grupAy, grupKayitlar, grupRaporlar, grupEkran });
            sayfaAna.Name = "sayfaAna";
            sayfaAna.Text = "Ana Sayfa";
            // 
            // grupAy
            // 
            grupAy.ItemLinks.Add(btnOncekiAy);
            grupAy.ItemLinks.Add(btnBuAy);
            grupAy.ItemLinks.Add(btnSonrakiAy);
            grupAy.Name = "grupAy";
            grupAy.Text = "Ay seçimi";
            // 
            // grupKayitlar
            // 
            grupKayitlar.ItemLinks.Add(btnIslemler);
            grupKayitlar.ItemLinks.Add(btnKategoriler);
            grupKayitlar.ItemLinks.Add(btnHesaplar);
            grupKayitlar.ItemLinks.Add(btnButceler);
            grupKayitlar.Name = "grupKayitlar";
            grupKayitlar.Text = "Kayıtlar";
            // 
            // grupRaporlar
            // 
            grupRaporlar.ItemLinks.Add(btnOzet);
            grupRaporlar.ItemLinks.Add(btnAnaliz);
            grupRaporlar.ItemLinks.Add(btnPdf);
            grupRaporlar.Name = "grupRaporlar";
            grupRaporlar.Text = "Raporlar";
            // 
            // grupEkran
            // 
            grupEkran.ItemLinks.Add(btnYenile);
            grupEkran.ItemLinks.Add(btnTema);
            grupEkran.ItemLinks.Add(btnAyarlar);
            grupEkran.Name = "grupEkran";
            grupEkran.Text = "Program";
            // 
            // lblAy
            // 
            lblAy.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblAy.Appearance.Options.UseFont = true;
            lblAy.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblAy.Dock = DockStyle.Top;
            lblAy.Location = new Point(0, 158);
            lblAy.Name = "lblAy";
            lblAy.Padding = new Padding(12, 0, 0, 0);
            lblAy.Size = new Size(1000, 50);
            lblAy.TabIndex = 1;
            // 
            // tabloKartlar
            // 
            tabloKartlar.ColumnCount = 4;
            tabloKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tabloKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tabloKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tabloKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tabloKartlar.Controls.Add(grpGelir, 0, 0);
            tabloKartlar.Controls.Add(grpGider, 1, 0);
            tabloKartlar.Controls.Add(grpNet, 2, 0);
            tabloKartlar.Controls.Add(grpBakiye, 3, 0);
            tabloKartlar.Dock = DockStyle.Top;
            tabloKartlar.Location = new Point(0, 208);
            tabloKartlar.Name = "tabloKartlar";
            tabloKartlar.Padding = new Padding(8, 0, 8, 4);
            tabloKartlar.RowCount = 1;
            tabloKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tabloKartlar.Size = new Size(1000, 110);
            tabloKartlar.TabIndex = 2;
            // 
            // grpGelir
            // 
            grpGelir.Controls.Add(lblGelir);
            grpGelir.CaptionImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Business_DollarCircled.svg";
            grpGelir.CaptionImageOptions.SvgImageSize = new Size(20, 20);
            grpGelir.Dock = DockStyle.Fill;
            grpGelir.Location = new Point(11, 3);
            grpGelir.Name = "grpGelir";
            grpGelir.Size = new Size(240, 100);
            grpGelir.TabIndex = 0;
            grpGelir.Text = "Gelir";
            // 
            // lblGelir
            // 
            lblGelir.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblGelir.Appearance.ForeColor = Color.ForestGreen;
            lblGelir.Appearance.Options.UseFont = true;
            lblGelir.Appearance.Options.UseForeColor = true;
            lblGelir.Appearance.Options.UseTextOptions = true;
            lblGelir.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblGelir.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblGelir.Dock = DockStyle.Fill;
            lblGelir.Location = new Point(2, 23);
            lblGelir.Name = "lblGelir";
            lblGelir.Size = new Size(236, 75);
            lblGelir.TabIndex = 0;
            lblGelir.Text = "0,00 TL";
            // 
            // grpGider
            // 
            grpGider.Controls.Add(lblGider);
            grpGider.CaptionImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Business_Cash.svg";
            grpGider.CaptionImageOptions.SvgImageSize = new Size(20, 20);
            grpGider.Dock = DockStyle.Fill;
            grpGider.Location = new Point(257, 3);
            grpGider.Name = "grpGider";
            grpGider.Size = new Size(240, 100);
            grpGider.TabIndex = 1;
            grpGider.Text = "Gider";
            // 
            // lblGider
            // 
            lblGider.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblGider.Appearance.ForeColor = Color.Firebrick;
            lblGider.Appearance.Options.UseFont = true;
            lblGider.Appearance.Options.UseForeColor = true;
            lblGider.Appearance.Options.UseTextOptions = true;
            lblGider.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblGider.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblGider.Dock = DockStyle.Fill;
            lblGider.Location = new Point(2, 23);
            lblGider.Name = "lblGider";
            lblGider.Size = new Size(236, 75);
            lblGider.TabIndex = 0;
            lblGider.Text = "0,00 TL";
            // 
            // grpNet
            // 
            grpNet.Controls.Add(lblNet);
            grpNet.CaptionImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Business_Calculator.svg";
            grpNet.CaptionImageOptions.SvgImageSize = new Size(20, 20);
            grpNet.Dock = DockStyle.Fill;
            grpNet.Location = new Point(503, 3);
            grpNet.Name = "grpNet";
            grpNet.Size = new Size(240, 100);
            grpNet.TabIndex = 2;
            grpNet.Text = "Kalan (gelir - gider)";
            // 
            // lblNet
            // 
            lblNet.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblNet.Appearance.Options.UseFont = true;
            lblNet.Appearance.Options.UseTextOptions = true;
            lblNet.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblNet.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblNet.Dock = DockStyle.Fill;
            lblNet.Location = new Point(2, 23);
            lblNet.Name = "lblNet";
            lblNet.Size = new Size(236, 75);
            lblNet.TabIndex = 0;
            lblNet.Text = "0,00 TL";
            // 
            // grpBakiye
            // 
            grpBakiye.Controls.Add(lblBakiye);
            grpBakiye.CaptionImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Business_Bank.svg";
            grpBakiye.CaptionImageOptions.SvgImageSize = new Size(20, 20);
            grpBakiye.Dock = DockStyle.Fill;
            grpBakiye.Location = new Point(749, 3);
            grpBakiye.Name = "grpBakiye";
            grpBakiye.Size = new Size(240, 100);
            grpBakiye.TabIndex = 3;
            grpBakiye.Text = "Toplam bakiye (tüm hesaplar)";
            // 
            // lblBakiye
            // 
            lblBakiye.Appearance.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBakiye.Appearance.Options.UseFont = true;
            lblBakiye.Appearance.Options.UseTextOptions = true;
            lblBakiye.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            lblBakiye.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblBakiye.Dock = DockStyle.Fill;
            lblBakiye.Location = new Point(2, 23);
            lblBakiye.Name = "lblBakiye";
            lblBakiye.Size = new Size(236, 75);
            lblBakiye.TabIndex = 0;
            lblBakiye.Text = "0,00 TL";
            // 
            // tabloListeler
            // 
            tabloListeler.ColumnCount = 2;
            tabloListeler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tabloListeler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tabloListeler.Controls.Add(grpUyarilar, 0, 0);
            tabloListeler.Controls.Add(grpSonIslemler, 1, 0);
            tabloListeler.Dock = DockStyle.Fill;
            tabloListeler.Location = new Point(0, 318);
            tabloListeler.Name = "tabloListeler";
            tabloListeler.Padding = new Padding(8, 0, 8, 4);
            tabloListeler.RowCount = 1;
            tabloListeler.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tabloListeler.Size = new Size(1000, 282);
            tabloListeler.TabIndex = 3;
            // 
            // grpUyarilar
            // 
            grpUyarilar.Controls.Add(lstUyarilar);
            grpUyarilar.CaptionImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Security_WarningCircled1.svg";
            grpUyarilar.CaptionImageOptions.SvgImageSize = new Size(20, 20);
            grpUyarilar.Dock = DockStyle.Fill;
            grpUyarilar.Location = new Point(11, 3);
            grpUyarilar.Name = "grpUyarilar";
            grpUyarilar.Size = new Size(486, 272);
            grpUyarilar.TabIndex = 0;
            grpUyarilar.Text = "Bütçe uyarıları";
            // 
            // lstUyarilar
            // 
            lstUyarilar.Dock = DockStyle.Fill;
            lstUyarilar.ItemHeight = 28;
            lstUyarilar.Location = new Point(2, 23);
            lstUyarilar.Name = "lstUyarilar";
            lstUyarilar.SelectionMode = SelectionMode.None;
            lstUyarilar.Size = new Size(482, 247);
            lstUyarilar.TabIndex = 0;
            // 
            // grpSonIslemler
            // 
            grpSonIslemler.Controls.Add(lstSonIslemler);
            grpSonIslemler.CaptionImageOptions.ImageUri.Uri = "SvgImages/Icon Builder/Business_Money.svg";
            grpSonIslemler.CaptionImageOptions.SvgImageSize = new Size(20, 20);
            grpSonIslemler.Dock = DockStyle.Fill;
            grpSonIslemler.Location = new Point(503, 3);
            grpSonIslemler.Name = "grpSonIslemler";
            grpSonIslemler.Size = new Size(486, 272);
            grpSonIslemler.TabIndex = 1;
            grpSonIslemler.Text = "Son işlemler";
            // 
            // lstSonIslemler
            // 
            lstSonIslemler.Dock = DockStyle.Fill;
            lstSonIslemler.ItemHeight = 28;
            lstSonIslemler.Location = new Point(2, 23);
            lstSonIslemler.Name = "lstSonIslemler";
            lstSonIslemler.SelectionMode = SelectionMode.None;
            lstSonIslemler.Size = new Size(482, 247);
            lstSonIslemler.TabIndex = 0;
            lstSonIslemler.DrawItem += lstSonIslemler_DrawItem;
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(tabloListeler);
            Controls.Add(tabloKartlar);
            Controls.Add(lblAy);
            Controls.Add(ribbon);
            MinimumSize = new Size(900, 550);
            Name = "AnaForm";
            Ribbon = ribbon;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bütçe Takip";
            Load += AnaForm_Load;
            ((System.ComponentModel.ISupportInitialize)ribbon).EndInit();
            tabloKartlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grpGelir).EndInit();
            grpGelir.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grpGider).EndInit();
            grpGider.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grpNet).EndInit();
            grpNet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grpBakiye).EndInit();
            grpBakiye.ResumeLayout(false);
            tabloListeler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grpUyarilar).EndInit();
            grpUyarilar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)lstUyarilar).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpSonIslemler).EndInit();
            grpSonIslemler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)lstSonIslemler).EndInit();
            ResumeLayout(false);
            PerformLayout();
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
        private DevExpress.XtraBars.BarButtonItem btnTema;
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
