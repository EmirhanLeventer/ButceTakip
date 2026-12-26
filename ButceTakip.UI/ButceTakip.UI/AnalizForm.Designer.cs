namespace ButceTakip.UI
{
    partial class AnalizForm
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
            this.lblBilgi = new DevExpress.XtraEditors.LabelControl();
            this.txtAnaliz = new DevExpress.XtraEditors.MemoEdit();
            this.btnAnaliz = new DevExpress.XtraEditors.SimpleButton();
            this.btnKapat = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtAnaliz.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBilgi
            // 
            this.lblBilgi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblBilgi.Appearance.Options.UseTextOptions = true;
            this.lblBilgi.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.lblBilgi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblBilgi.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblBilgi.Location = new System.Drawing.Point(16, 14);
            this.lblBilgi.Size = new System.Drawing.Size(568, 40);
            this.lblBilgi.Name = "lblBilgi";
            // 
            // txtAnaliz
            // 
            this.txtAnaliz.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtAnaliz.Location = new System.Drawing.Point(16, 60);
            this.txtAnaliz.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtAnaliz.Properties.Appearance.Options.UseFont = true;
            this.txtAnaliz.Properties.NullValuePrompt = "Analiz burada görünecek.";
            this.txtAnaliz.Properties.ReadOnly = true;
            this.txtAnaliz.Size = new System.Drawing.Size(568, 220);
            this.txtAnaliz.TabIndex = 2;
            this.txtAnaliz.Name = "txtAnaliz";
            // 
            // btnAnaliz
            // 
            this.btnAnaliz.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnAnaliz.Location = new System.Drawing.Point(364, 294);
            this.btnAnaliz.Size = new System.Drawing.Size(105, 34);
            this.btnAnaliz.TabIndex = 0;
            this.btnAnaliz.Text = "Analiz Et";
            this.btnAnaliz.Click += new System.EventHandler(this.btnAnaliz_Click);
            this.btnAnaliz.Name = "btnAnaliz";
            // 
            // btnKapat
            // 
            this.btnKapat.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnKapat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnKapat.Location = new System.Drawing.Point(479, 294);
            this.btnKapat.Size = new System.Drawing.Size(105, 34);
            this.btnKapat.TabIndex = 1;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.Name = "btnKapat";
            // 
            // AnalizForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new System.Drawing.Size(600, 342);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.txtAnaliz);
            this.Controls.Add(this.btnAnaliz);
            this.Controls.Add(this.btnKapat);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(480, 320);
            this.Name = "AnalizForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Aylık Analiz";
            this.Load += new System.EventHandler(this.AnalizForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.txtAnaliz.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBilgi;
        private DevExpress.XtraEditors.MemoEdit txtAnaliz;
        private DevExpress.XtraEditors.SimpleButton btnAnaliz;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
    }
}
