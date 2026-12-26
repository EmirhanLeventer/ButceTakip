namespace ButceTakip.UI
{
    partial class OzetForm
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
            this.lblToplamlar = new DevExpress.XtraEditors.LabelControl();
            this.tabloGrafikler = new System.Windows.Forms.TableLayoutPanel();
            this.grpKategoriler = new DevExpress.XtraEditors.GroupControl();
            this.chartKategoriler = new DevExpress.XtraCharts.ChartControl();
            this.grpAylar = new DevExpress.XtraEditors.GroupControl();
            this.chartAylar = new DevExpress.XtraCharts.ChartControl();
            ((System.ComponentModel.ISupportInitialize)(this.grpKategoriler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpAylar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartKategoriler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartAylar)).BeginInit();
            this.tabloGrafikler.SuspendLayout();
            this.grpKategoriler.SuspendLayout();
            this.grpAylar.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblToplamlar
            // 
            this.lblToplamlar.Appearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblToplamlar.Appearance.Options.UseFont = true;
            this.lblToplamlar.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblToplamlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblToplamlar.Location = new System.Drawing.Point(0, 0);
            this.lblToplamlar.Name = "lblToplamlar";
            this.lblToplamlar.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.lblToplamlar.Size = new System.Drawing.Size(960, 48);
            this.lblToplamlar.TabIndex = 0;
            // 
            // tabloGrafikler
            // 
            this.tabloGrafikler.ColumnCount = 2;
            this.tabloGrafikler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tabloGrafikler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tabloGrafikler.Controls.Add(this.grpKategoriler, 0, 0);
            this.tabloGrafikler.Controls.Add(this.grpAylar, 1, 0);
            this.tabloGrafikler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabloGrafikler.Location = new System.Drawing.Point(0, 48);
            this.tabloGrafikler.Name = "tabloGrafikler";
            this.tabloGrafikler.Padding = new System.Windows.Forms.Padding(8, 0, 8, 8);
            this.tabloGrafikler.RowCount = 1;
            this.tabloGrafikler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tabloGrafikler.Size = new System.Drawing.Size(960, 432);
            this.tabloGrafikler.TabIndex = 1;
            // 
            // grpKategoriler
            // 
            this.grpKategoriler.Controls.Add(this.chartKategoriler);
            this.grpKategoriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpKategoriler.Name = "grpKategoriler";
            this.grpKategoriler.TabIndex = 0;
            this.grpKategoriler.Text = "Kategoriye göre gider (TL)";
            // 
            // chartKategoriler
            // 
            this.chartKategoriler.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.chartKategoriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartKategoriler.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.chartKategoriler.Name = "chartKategoriler";
            this.chartKategoriler.TabIndex = 0;
            // 
            // grpAylar
            // 
            this.grpAylar.Controls.Add(this.chartAylar);
            this.grpAylar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAylar.Name = "grpAylar";
            this.grpAylar.TabIndex = 1;
            this.grpAylar.Text = "Son 6 ay: gelir ve gider (TL)";
            // 
            // chartAylar
            // 
            this.chartAylar.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            this.chartAylar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartAylar.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Center;
            this.chartAylar.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.TopOutside;
            this.chartAylar.Legend.Direction = DevExpress.XtraCharts.LegendDirection.LeftToRight;
            this.chartAylar.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            this.chartAylar.Name = "chartAylar";
            this.chartAylar.TabIndex = 0;
            // 
            // OzetForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 480);
            this.Controls.Add(this.tabloGrafikler);
            this.Controls.Add(this.lblToplamlar);
            this.MinimumSize = new System.Drawing.Size(800, 400);
            this.Name = "OzetForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Özet";
            this.Load += new System.EventHandler(this.OzetForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grpKategoriler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpAylar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartKategoriler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartAylar)).EndInit();
            this.tabloGrafikler.ResumeLayout(false);
            this.grpKategoriler.ResumeLayout(false);
            this.grpAylar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblToplamlar;
        private System.Windows.Forms.TableLayoutPanel tabloGrafikler;
        private DevExpress.XtraEditors.GroupControl grpKategoriler;
        private DevExpress.XtraCharts.ChartControl chartKategoriler;
        private DevExpress.XtraEditors.GroupControl grpAylar;
        private DevExpress.XtraCharts.ChartControl chartAylar;
    }
}
