using System;
using System.Windows.Forms;

namespace SogukDosya
{
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();
        }

        private void FrmGiris_Load(object sender, EventArgs e)
        {
            
            txtSifre.UseSystemPasswordChar = true;
            this.AcceptButton = btnGiris;
            
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (kullaniciAdi == "" || sifre == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.");
                return;
            }

            try
            {
                int id = Veritabani.GirisKontrol(kullaniciAdi, sifre);

                if (id == -1)
                {
                    MessageBox.Show("Kullanıcı adı veya şifre yanlış.");
                    txtSifre.Clear();
                    txtSifre.Focus();
                }
                else
                {
                    
                    FrmVakaArsivi arsiv = new FrmVakaArsivi(id, kullaniciAdi);
                    arsiv.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            FrmKayit kayit = new FrmKayit();
            kayit.ShowDialog();
            txtSifre.Clear();
        }
    }
}