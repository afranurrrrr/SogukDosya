namespace SogukDosya
{
    partial class FrmKayit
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
            this.pnlKayit = new System.Windows.Forms.Panel();
            this.btnGeri = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.txtSifreTekrar = new System.Windows.Forms.TextBox();
            this.lblSifreTekrar = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.pnlCizgi = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblArsiv = new System.Windows.Forms.Label();
            this.pnlKayit.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlKayit
            // 
            this.pnlKayit.BackColor = System.Drawing.Color.FromArgb(20, 22, 26);
            this.pnlKayit.Controls.Add(this.btnGeri);
            this.pnlKayit.Controls.Add(this.btnKaydet);
            this.pnlKayit.Controls.Add(this.txtSifreTekrar);
            this.pnlKayit.Controls.Add(this.lblSifreTekrar);
            this.pnlKayit.Controls.Add(this.txtSifre);
            this.pnlKayit.Controls.Add(this.lblSifre);
            this.pnlKayit.Controls.Add(this.txtKullaniciAdi);
            this.pnlKayit.Controls.Add(this.lblKullaniciAdi);
            this.pnlKayit.Controls.Add(this.pnlCizgi);
            this.pnlKayit.Controls.Add(this.lblBaslik);
            this.pnlKayit.Controls.Add(this.lblArsiv);
            this.pnlKayit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKayit.Location = new System.Drawing.Point(0, 0);
            this.pnlKayit.Name = "pnlKayit";
            this.pnlKayit.Size = new System.Drawing.Size(404, 415);
            this.pnlKayit.TabIndex = 0;
            // 
            // lblArsiv
            // 
            this.lblArsiv.AutoSize = true;
            this.lblArsiv.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblArsiv.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.lblArsiv.Location = new System.Drawing.Point(72, 24);
            this.lblArsiv.Name = "lblArsiv";
            this.lblArsiv.Size = new System.Drawing.Size(140, 14);
            this.lblArsiv.TabIndex = 0;
            this.lblArsiv.Text = "YENİ DEDEKTİF KAYDI";
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.lblBaslik.Location = new System.Drawing.Point(68, 44);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(176, 32);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "Hesap Oluştur";
            // 
            // pnlCizgi
            // 
            this.pnlCizgi.BackColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.pnlCizgi.Location = new System.Drawing.Point(72, 84);
            this.pnlCizgi.Name = "pnlCizgi";
            this.pnlCizgi.Size = new System.Drawing.Size(260, 2);
            this.pnlCizgi.TabIndex = 2;
            // 
            // lblKullaniciAdi
            // 
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKullaniciAdi.ForeColor = System.Drawing.Color.FromArgb(180, 185, 195);
            this.lblKullaniciAdi.Location = new System.Drawing.Point(72, 102);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(76, 15);
            this.lblKullaniciAdi.TabIndex = 3;
            this.lblKullaniciAdi.Text = "Kullanıcı Adı";
            // 
            // txtKullaniciAdi
            // 
            this.txtKullaniciAdi.BackColor = System.Drawing.Color.FromArgb(35, 38, 45);
            this.txtKullaniciAdi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKullaniciAdi.ForeColor = System.Drawing.Color.White;
            this.txtKullaniciAdi.Location = new System.Drawing.Point(72, 122);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(260, 27);
            this.txtKullaniciAdi.TabIndex = 4;
            // 
            // lblSifre
            // 
            this.lblSifre.AutoSize = true;
            this.lblSifre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSifre.ForeColor = System.Drawing.Color.FromArgb(180, 185, 195);
            this.lblSifre.Location = new System.Drawing.Point(72, 164);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(30, 15);
            this.lblSifre.TabIndex = 5;
            this.lblSifre.Text = "Şifre";
            // 
            // txtSifre
            // 
            this.txtSifre.BackColor = System.Drawing.Color.FromArgb(35, 38, 45);
            this.txtSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSifre.ForeColor = System.Drawing.Color.White;
            this.txtSifre.Location = new System.Drawing.Point(72, 184);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(260, 27);
            this.txtSifre.TabIndex = 6;
            this.txtSifre.UseSystemPasswordChar = true;
            // 
            // lblSifreTekrar
            // 
            this.lblSifreTekrar.AutoSize = true;
            this.lblSifreTekrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblSifreTekrar.ForeColor = System.Drawing.Color.FromArgb(180, 185, 195);
            this.lblSifreTekrar.Location = new System.Drawing.Point(72, 226);
            this.lblSifreTekrar.Name = "lblSifreTekrar";
            this.lblSifreTekrar.Size = new System.Drawing.Size(67, 15);
            this.lblSifreTekrar.TabIndex = 7;
            this.lblSifreTekrar.Text = "Şifre Tekrar";
            // 
            // txtSifreTekrar
            // 
            this.txtSifreTekrar.BackColor = System.Drawing.Color.FromArgb(35, 38, 45);
            this.txtSifreTekrar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSifreTekrar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSifreTekrar.ForeColor = System.Drawing.Color.White;
            this.txtSifreTekrar.Location = new System.Drawing.Point(72, 246);
            this.txtSifreTekrar.Name = "txtSifreTekrar";
            this.txtSifreTekrar.Size = new System.Drawing.Size(260, 27);
            this.txtSifreTekrar.TabIndex = 8;
            this.txtSifreTekrar.UseSystemPasswordChar = true;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.ForeColor = System.Drawing.Color.FromArgb(18, 20, 24);
            this.btnKaydet.Location = new System.Drawing.Point(72, 298);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(260, 38);
            this.btnKaydet.TabIndex = 9;
            this.btnKaydet.Text = "KAYDI TAMAMLA";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnGeri
            // 
            this.btnGeri.BackColor = System.Drawing.Color.FromArgb(20, 22, 26);
            this.btnGeri.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGeri.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.btnGeri.FlatAppearance.BorderSize = 1;
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeri.ForeColor = System.Drawing.Color.FromArgb(218, 165, 32);
            this.btnGeri.Location = new System.Drawing.Point(72, 348);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(260, 34);
            this.btnGeri.TabIndex = 10;
            this.btnGeri.Text = "İptal / Geri Dön";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // FrmKayit
            // 
            this.AcceptButton = this.btnKaydet;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(20, 22, 26);
            this.CancelButton = this.btnGeri;
            this.ClientSize = new System.Drawing.Size(404, 415);
            this.Controls.Add(this.pnlKayit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmKayit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Soğuk Dosya - Yeni Kayıt";
            this.Load += new System.EventHandler(this.FrmKayit_Load);
            this.pnlKayit.ResumeLayout(false);
            this.pnlKayit.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlKayit;
        private System.Windows.Forms.Label lblArsiv;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Panel pnlCizgi;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Label lblSifreTekrar;
        private System.Windows.Forms.TextBox txtSifreTekrar;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnGeri;
    }
}