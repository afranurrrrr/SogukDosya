namespace SogukDosya
{
    partial class FrmDelilPanosu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblDosyaNo = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblDurum = new System.Windows.Forms.Label();
            this.pnlCizgi = new System.Windows.Forms.Panel();
            this.pnlOzet = new System.Windows.Forms.Panel();
            this.lblOzet = new System.Windows.Forms.Label();
            this.lblOzetBaslik = new System.Windows.Forms.Label();
            this.pnlDeliller = new System.Windows.Forms.Panel();
            this.lstDeliller = new System.Windows.Forms.ListBox();
            this.lblDelillerBaslik = new System.Windows.Forms.Label();
            this.pnlSupheliler = new System.Windows.Forms.Panel();
            this.lstSupheliler = new System.Windows.Forms.ListBox();
            this.lblSuphelilerBaslik = new System.Windows.Forms.Label();
            this.pnlDetay = new System.Windows.Forms.Panel();
            this.btnSucla = new System.Windows.Forms.Button();
            this.cmbSuclu = new System.Windows.Forms.ComboBox();
            this.lblSuclama = new System.Windows.Forms.Label();
            this.txtDetay = new System.Windows.Forms.TextBox();
            this.lblDetayBaslik = new System.Windows.Forms.Label();
            this.btnGeriDon = new System.Windows.Forms.Button();
            this.lblIpucu = new System.Windows.Forms.Label();
            this.pnlOzet.SuspendLayout();
            this.pnlDeliller.SuspendLayout();
            this.pnlSupheliler.SuspendLayout();
            this.pnlDetay.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblDosyaNo
            // 
            this.lblDosyaNo.AutoSize = true;
            this.lblDosyaNo.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDosyaNo.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.lblDosyaNo.Location = new System.Drawing.Point(30, 18);
            this.lblDosyaNo.Name = "lblDosyaNo";
            this.lblDosyaNo.Size = new System.Drawing.Size(119, 14);
            this.lblDosyaNo.TabIndex = 0;
            this.lblDosyaNo.Text = "VAKA DOSYASI #000";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.lblBaslik.Location = new System.Drawing.Point(27, 36);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(193, 32);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "Vaka Yükleniyor";
            // 
            // lblDurum
            // 
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDurum.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.lblDurum.Location = new System.Drawing.Point(550, 44);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(320, 22);
            this.lblDurum.TabIndex = 2;
            this.lblDurum.Text = "Zorluk: -  |  Kalan Hak: 2";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlCizgi
            // 
            this.pnlCizgi.BackColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.pnlCizgi.Location = new System.Drawing.Point(30, 76);
            this.pnlCizgi.Name = "pnlCizgi";
            this.pnlCizgi.Size = new System.Drawing.Size(840, 2);
            this.pnlCizgi.TabIndex = 3;
            // 
            // pnlOzet
            // 
            this.pnlOzet.BackColor = System.Drawing.Color.FromArgb(28, 31, 38);
            this.pnlOzet.Controls.Add(this.lblOzet);
            this.pnlOzet.Controls.Add(this.lblOzetBaslik);
            this.pnlOzet.Location = new System.Drawing.Point(30, 88);
            this.pnlOzet.Name = "pnlOzet";
            this.pnlOzet.Size = new System.Drawing.Size(840, 64);
            this.pnlOzet.TabIndex = 4;
            this.pnlOzet.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKutu_Paint);
            // 
            // lblOzetBaslik
            // 
            this.lblOzetBaslik.AutoSize = true;
            this.lblOzetBaslik.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOzetBaslik.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.lblOzetBaslik.Location = new System.Drawing.Point(12, 8);
            this.lblOzetBaslik.Name = "lblOzetBaslik";
            this.lblOzetBaslik.Size = new System.Drawing.Size(70, 13);
            this.lblOzetBaslik.TabIndex = 0;
            this.lblOzetBaslik.Text = "OLAY ÖZETİ";
            // 
            // lblOzet
            // 
            this.lblOzet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblOzet.ForeColor = System.Drawing.Color.FromArgb(225, 228, 235);
            this.lblOzet.Location = new System.Drawing.Point(12, 24);
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Size = new System.Drawing.Size(816, 34);
            this.lblOzet.TabIndex = 1;
            this.lblOzet.Text = "Vaka özeti burada görünecek...";
            // 
            // pnlDeliller
            // 
            this.pnlDeliller.BackColor = System.Drawing.Color.FromArgb(28, 31, 38);
            this.pnlDeliller.Controls.Add(this.lstDeliller);
            this.pnlDeliller.Controls.Add(this.lblDelillerBaslik);
            this.pnlDeliller.Location = new System.Drawing.Point(30, 164);
            this.pnlDeliller.Name = "pnlDeliller";
            this.pnlDeliller.Size = new System.Drawing.Size(250, 310);
            this.pnlDeliller.TabIndex = 5;
            this.pnlDeliller.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKutu_Paint);
            // 
            // lblDelillerBaslik
            // 
            this.lblDelillerBaslik.AutoSize = true;
            this.lblDelillerBaslik.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDelillerBaslik.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.lblDelillerBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblDelillerBaslik.Name = "lblDelillerBaslik";
            this.lblDelillerBaslik.Size = new System.Drawing.Size(160, 13);
            this.lblDelillerBaslik.TabIndex = 0;
            this.lblDelillerBaslik.Text = "DELİLLER (İncelemek için seç)";
            // 
            // lstDeliller
            // 
            this.lstDeliller.BackColor = System.Drawing.Color.FromArgb(35, 38, 45);
            this.lstDeliller.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstDeliller.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstDeliller.ForeColor = System.Drawing.Color.White;
            this.lstDeliller.FormattingEnabled = true;
            this.lstDeliller.IntegralHeight = false;
            this.lstDeliller.ItemHeight = 17;
            this.lstDeliller.Location = new System.Drawing.Point(12, 32);
            this.lstDeliller.Name = "lstDeliller";
            this.lstDeliller.Size = new System.Drawing.Size(226, 266);
            this.lstDeliller.TabIndex = 1;
            this.lstDeliller.SelectedIndexChanged += new System.EventHandler(this.lstDeliller_SelectedIndexChanged);
            // 
            // pnlSupheliler
            // 
            this.pnlSupheliler.BackColor = System.Drawing.Color.FromArgb(28, 31, 38);
            this.pnlSupheliler.Controls.Add(this.lstSupheliler);
            this.pnlSupheliler.Controls.Add(this.lblSuphelilerBaslik);
            this.pnlSupheliler.Location = new System.Drawing.Point(296, 164);
            this.pnlSupheliler.Name = "pnlSupheliler";
            this.pnlSupheliler.Size = new System.Drawing.Size(250, 310);
            this.pnlSupheliler.TabIndex = 6;
            this.pnlSupheliler.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKutu_Paint);
            // 
            // lblSuphelilerBaslik
            // 
            this.lblSuphelilerBaslik.AutoSize = true;
            this.lblSuphelilerBaslik.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSuphelilerBaslik.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.lblSuphelilerBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblSuphelilerBaslik.Name = "lblSuphelilerBaslik";
            this.lblSuphelilerBaslik.Size = new System.Drawing.Size(166, 13);
            this.lblSuphelilerBaslik.TabIndex = 0;
            this.lblSuphelilerBaslik.Text = "ŞÜPHELİLER (İfade için seç)";
            // 
            // lstSupheliler
            // 
            this.lstSupheliler.BackColor = System.Drawing.Color.FromArgb(35, 38, 45);
            this.lstSupheliler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstSupheliler.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstSupheliler.ForeColor = System.Drawing.Color.White;
            this.lstSupheliler.FormattingEnabled = true;
            this.lstSupheliler.IntegralHeight = false;
            this.lstSupheliler.ItemHeight = 17;
            this.lstSupheliler.Location = new System.Drawing.Point(12, 32);
            this.lstSupheliler.Name = "lstSupheliler";
            this.lstSupheliler.Size = new System.Drawing.Size(226, 266);
            this.lstSupheliler.TabIndex = 1;
            this.lstSupheliler.SelectedIndexChanged += new System.EventHandler(this.lstSupheliler_SelectedIndexChanged);
            // 
            // pnlDetay
            // 
            this.pnlDetay.BackColor = System.Drawing.Color.FromArgb(28, 31, 38);
            this.pnlDetay.Controls.Add(this.btnSucla);
            this.pnlDetay.Controls.Add(this.cmbSuclu);
            this.pnlDetay.Controls.Add(this.lblSuclama);
            this.pnlDetay.Controls.Add(this.txtDetay);
            this.pnlDetay.Controls.Add(this.lblDetayBaslik);
            this.pnlDetay.Location = new System.Drawing.Point(562, 164);
            this.pnlDetay.Name = "pnlDetay";
            this.pnlDetay.Size = new System.Drawing.Size(308, 310);
            this.pnlDetay.TabIndex = 7;
            this.pnlDetay.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKutu_Paint);
            // 
            // lblDetayBaslik
            // 
            this.lblDetayBaslik.AutoSize = true;
            this.lblDetayBaslik.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblDetayBaslik.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.lblDetayBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblDetayBaslik.Name = "lblDetayBaslik";
            this.lblDetayBaslik.Size = new System.Drawing.Size(148, 13);
            this.lblDetayBaslik.TabIndex = 0;
            this.lblDetayBaslik.Text = "İNCELEME / İFADE METNİ";
            // 
            // txtDetay
            // 
            this.txtDetay.BackColor = System.Drawing.Color.FromArgb(35, 38, 45);
            this.txtDetay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDetay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtDetay.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.txtDetay.Location = new System.Drawing.Point(12, 32);
            this.txtDetay.Multiline = true;
            this.txtDetay.Name = "txtDetay";
            this.txtDetay.ReadOnly = true;
            this.txtDetay.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetay.Size = new System.Drawing.Size(284, 152);
            this.txtDetay.TabIndex = 1;
            this.txtDetay.Text = "Sol taraftan bir delil veya şüpheli seçerek detayları okuyabilirsin.";
            // 
            // lblSuclama
            // 
            this.lblSuclama.AutoSize = true;
            this.lblSuclama.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSuclama.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.lblSuclama.Location = new System.Drawing.Point(12, 198);
            this.lblSuclama.Name = "lblSuclama";
            this.lblSuclama.Size = new System.Drawing.Size(136, 13);
            this.lblSuclama.TabIndex = 2;
            this.lblSuclama.Text = "SUÇLUYU SEÇ VE SUÇLA";
            // 
            // cmbSuclu
            // 
            this.cmbSuclu.BackColor = System.Drawing.Color.FromArgb(35, 38, 45);
            this.cmbSuclu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSuclu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbSuclu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSuclu.ForeColor = System.Drawing.Color.White;
            this.cmbSuclu.FormattingEnabled = true;
            this.cmbSuclu.Location = new System.Drawing.Point(12, 218);
            this.cmbSuclu.Name = "cmbSuclu";
            this.cmbSuclu.Size = new System.Drawing.Size(284, 25);
            this.cmbSuclu.TabIndex = 3;
            // 
            // btnSucla
            // 
            this.btnSucla.BackColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.btnSucla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSucla.FlatAppearance.BorderSize = 0;
            this.btnSucla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSucla.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSucla.ForeColor = System.Drawing.Color.FromArgb(18, 20, 24);
            this.btnSucla.Location = new System.Drawing.Point(12, 256);
            this.btnSucla.Name = "btnSucla";
            this.btnSucla.Size = new System.Drawing.Size(284, 42);
            this.btnSucla.TabIndex = 4;
            this.btnSucla.Text = "SUÇLA VE DOSYAYI KAPAT";
            this.btnSucla.UseVisualStyleBackColor = false;
            this.btnSucla.Click += new System.EventHandler(this.btnSucla_Click);
            // 
            // btnGeriDon
            // 
            this.btnGeriDon.BackColor = System.Drawing.Color.FromArgb(20, 22, 26);
            this.btnGeriDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGeriDon.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.btnGeriDon.FlatAppearance.BorderSize = 1;
            this.btnGeriDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeriDon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeriDon.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.btnGeriDon.Location = new System.Drawing.Point(30, 488);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(200, 36);
            this.btnGeriDon.TabIndex = 8;
            this.btnGeriDon.Text = "← VAKA ARŞİVİNE DÖN";
            this.btnGeriDon.UseVisualStyleBackColor = false;
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);
            // 
            // lblIpucu
            // 
            this.lblIpucu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblIpucu.ForeColor = System.Drawing.Color.FromArgb(165, 170, 180);
            this.lblIpucu.Location = new System.Drawing.Point(250, 496);
            this.lblIpucu.Name = "lblIpucu";
            this.lblIpucu.Size = new System.Drawing.Size(620, 20);
            this.lblIpucu.TabIndex = 9;
            this.lblIpucu.Text = "İlk tahminde doğru bilirsen tam puan, ikinci tahminde yarım puan kazanırsın.";
            this.lblIpucu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // FrmDelilPanosu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(20, 22, 26);
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.lblIpucu);
            this.Controls.Add(this.btnGeriDon);
            this.Controls.Add(this.pnlDetay);
            this.Controls.Add(this.pnlSupheliler);
            this.Controls.Add(this.pnlDeliller);
            this.Controls.Add(this.pnlOzet);
            this.Controls.Add(this.pnlCizgi);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblDosyaNo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmDelilPanosu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soğuk Dosya - Delil Panosu";
            this.Load += new System.EventHandler(this.FrmDelilPanosu_Load);
            this.pnlOzet.ResumeLayout(false);
            this.pnlOzet.PerformLayout();
            this.pnlDeliller.ResumeLayout(false);
            this.pnlDeliller.PerformLayout();
            this.pnlSupheliler.ResumeLayout(false);
            this.pnlSupheliler.PerformLayout();
            this.pnlDetay.ResumeLayout(false);
            this.pnlDetay.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblDosyaNo;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Panel pnlCizgi;
        private System.Windows.Forms.Panel pnlOzet;
        private System.Windows.Forms.Label lblOzetBaslik;
        private System.Windows.Forms.Label lblOzet;
        private System.Windows.Forms.Panel pnlDeliller;
        private System.Windows.Forms.Label lblDelillerBaslik;
        private System.Windows.Forms.ListBox lstDeliller;
        private System.Windows.Forms.Panel pnlSupheliler;
        private System.Windows.Forms.Label lblSuphelilerBaslik;
        private System.Windows.Forms.ListBox lstSupheliler;
        private System.Windows.Forms.Panel pnlDetay;
        private System.Windows.Forms.Label lblDetayBaslik;
        private System.Windows.Forms.TextBox txtDetay;
        private System.Windows.Forms.Label lblSuclama;
        private System.Windows.Forms.ComboBox cmbSuclu;
        private System.Windows.Forms.Button btnSucla;
        private System.Windows.Forms.Button btnGeriDon;
        private System.Windows.Forms.Label lblIpucu;
    }
}