namespace SogukDosya
{
    partial class FrmRapor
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
            this.lblUstBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblOzetBilgi = new System.Windows.Forms.Label();
            this.pnlCizgi = new System.Windows.Forms.Panel();
            this.pnlKendiSkor = new System.Windows.Forms.Panel();
            this.dgvBenimSkorlar = new System.Windows.Forms.DataGridView();
            this.lblKendiBaslik = new System.Windows.Forms.Label();
            this.pnlLiderlik = new System.Windows.Forms.Panel();
            this.dgvLiderlik = new System.Windows.Forms.DataGridView();
            this.lblLiderlikBaslik = new System.Windows.Forms.Label();
            this.btnYenile = new System.Windows.Forms.Button();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.btnKapat = new System.Windows.Forms.Button();
            this.pnlKendiSkor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBenimSkorlar)).BeginInit();
            this.pnlLiderlik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLiderlik)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUstBaslik
            // 
            this.lblUstBaslik.AutoSize = true;
            this.lblUstBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblUstBaslik.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.lblUstBaslik.Location = new System.Drawing.Point(30, 18);
            this.lblUstBaslik.Name = "lblUstBaslik";
            this.lblUstBaslik.Size = new System.Drawing.Size(222, 15);
            this.lblUstBaslik.TabIndex = 1;
            this.lblUstBaslik.Text = "EMNİYET ARŞİVİ // PERFORMANS RAPORU";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.lblBaslik.Location = new System.Drawing.Point(27, 36);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(321, 32);
            this.lblBaslik.TabIndex = 2;
            this.lblBaslik.Text = "Skorlar ve Liderlik Tablosu";
            // 
            // lblOzetBilgi
            // 
            this.lblOzetBilgi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOzetBilgi.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.lblOzetBilgi.Location = new System.Drawing.Point(470, 42);
            this.lblOzetBilgi.Name = "lblOzetBilgi";
            this.lblOzetBilgi.Size = new System.Drawing.Size(400, 24);
            this.lblOzetBilgi.TabIndex = 3;
            this.lblOzetBilgi.Text = "Dedektif: -  |  Toplam: 0 Puan";
            this.lblOzetBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlCizgi
            // 
            this.pnlCizgi.BackColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.pnlCizgi.Location = new System.Drawing.Point(30, 76);
            this.pnlCizgi.Name = "pnlCizgi";
            this.pnlCizgi.Size = new System.Drawing.Size(840, 2);
            this.pnlCizgi.TabIndex = 4;
            // 
            // pnlKendiSkor
            // 
            this.pnlKendiSkor.BackColor = System.Drawing.Color.FromArgb(28, 31, 38);
            this.pnlKendiSkor.Controls.Add(this.dgvBenimSkorlar);
            this.pnlKendiSkor.Controls.Add(this.lblKendiBaslik);
            this.pnlKendiSkor.Location = new System.Drawing.Point(30, 92);
            this.pnlKendiSkor.Name = "pnlKendiSkor";
            this.pnlKendiSkor.Size = new System.Drawing.Size(412, 382);
            this.pnlKendiSkor.TabIndex = 5;
            this.pnlKendiSkor.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKutu_Paint);
            // 
            // lblKendiBaslik
            // 
            this.lblKendiBaslik.AutoSize = true;
            this.lblKendiBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKendiBaslik.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.lblKendiBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblKendiBaslik.Name = "lblKendiBaslik";
            this.lblKendiBaslik.Size = new System.Drawing.Size(134, 15);
            this.lblKendiBaslik.TabIndex = 0;
            this.lblKendiBaslik.Text = "GEÇMİŞ OYUNLARIM";
            // 
            // dgvBenimSkorlar
            // 
            this.dgvBenimSkorlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBenimSkorlar.Location = new System.Drawing.Point(12, 34);
            this.dgvBenimSkorlar.Name = "dgvBenimSkorlar";
            this.dgvBenimSkorlar.Size = new System.Drawing.Size(388, 336);
            this.dgvBenimSkorlar.TabIndex = 1;
            // 
            // pnlLiderlik
            // 
            this.pnlLiderlik.BackColor = System.Drawing.Color.FromArgb(28, 31, 38);
            this.pnlLiderlik.Controls.Add(this.dgvLiderlik);
            this.pnlLiderlik.Controls.Add(this.lblLiderlikBaslik);
            this.pnlLiderlik.Location = new System.Drawing.Point(458, 92);
            this.pnlLiderlik.Name = "pnlLiderlik";
            this.pnlLiderlik.Size = new System.Drawing.Size(412, 382);
            this.pnlLiderlik.TabIndex = 6;
            this.pnlLiderlik.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKutu_Paint);
            // 
            // lblLiderlikBaslik
            // 
            this.lblLiderlikBaslik.AutoSize = true;
            this.lblLiderlikBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLiderlikBaslik.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.lblLiderlikBaslik.Location = new System.Drawing.Point(12, 10);
            this.lblLiderlikBaslik.Name = "lblLiderlikBaslik";
            this.lblLiderlikBaslik.Size = new System.Drawing.Size(185, 15);
            this.lblLiderlikBaslik.TabIndex = 0;
            this.lblLiderlikBaslik.Text = "TÜM DEDEKTİFLER SIRALAMASI";
            // 
            // dgvLiderlik
            // 
            this.dgvLiderlik.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLiderlik.Location = new System.Drawing.Point(12, 34);
            this.dgvLiderlik.Name = "dgvLiderlik";
            this.dgvLiderlik.Size = new System.Drawing.Size(388, 336);
            this.dgvLiderlik.TabIndex = 1;
            // 
            // btnYenile
            // 
            this.btnYenile.BackColor = System.Drawing.Color.FromArgb(20, 22, 26);
            this.btnYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYenile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.btnYenile.FlatAppearance.BorderSize = 1;
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnYenile.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.btnYenile.Location = new System.Drawing.Point(30, 488);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(140, 36);
            this.btnYenile.TabIndex = 7;
            this.btnYenile.Text = "YENİLE";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // lblBilgi
            // 
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular);
            this.lblBilgi.ForeColor = System.Drawing.Color.FromArgb(165, 170, 180);
            this.lblBilgi.Location = new System.Drawing.Point(186, 496);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(508, 20);
            this.lblBilgi.TabIndex = 8;
            this.lblBilgi.Text = "Aktif hesabın liderlik tablosunda vurgulanır. Sıralama toplam puana göre yapılır.";
            this.lblBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnKapat
            // 
            this.btnKapat.BackColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKapat.ForeColor = System.Drawing.Color.FromArgb(18, 20, 24);
            this.btnKapat.Location = new System.Drawing.Point(710, 488);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(160, 36);
            this.btnKapat.TabIndex = 0;
            this.btnKapat.Text = "KAPAT";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // FrmRapor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(20, 22, 26);
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.pnlLiderlik);
            this.Controls.Add(this.pnlKendiSkor);
            this.Controls.Add(this.pnlCizgi);
            this.Controls.Add(this.lblOzetBilgi);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblUstBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmRapor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soğuk Dosya - Skorlar ve Sıralama";
            this.Load += new System.EventHandler(this.FrmRapor_Load);
            this.pnlKendiSkor.ResumeLayout(false);
            this.pnlKendiSkor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBenimSkorlar)).EndInit();
            this.pnlLiderlik.ResumeLayout(false);
            this.pnlLiderlik.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLiderlik)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblUstBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblOzetBilgi;
        private System.Windows.Forms.Panel pnlCizgi;
        private System.Windows.Forms.Panel pnlKendiSkor;
        private System.Windows.Forms.Label lblKendiBaslik;
        private System.Windows.Forms.DataGridView dgvBenimSkorlar;
        private System.Windows.Forms.Panel pnlLiderlik;
        private System.Windows.Forms.Label lblLiderlikBaslik;
        private System.Windows.Forms.DataGridView dgvLiderlik;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.Button btnKapat;
    }
}