using System;
using System.Windows.Forms;

namespace SogukDosya
{
    public partial class FrmKayit : Form
    {
        public FrmKayit()
        {
            InitializeComponent();
        }

        private void FrmKayit_Load(object sender, EventArgs e)
        {
            
            txtSifre.UseSystemPasswordChar = true;
            txtSifreTekrar.UseSystemPasswordChar = true;
            this.AcceptButton = btnKaydet;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;

            
            if (kullaniciAdi == "" || sifre == "" || sifreTekrar == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            
            if (kullaniciAdi.Length < 3)
            {
                MessageBox.Show("Kullanıcı adı en az 3 karakter olmalıdır.");
                txtKullaniciAdi.Focus();
                return;
            }

            
            if (sifre.Length < 4)
            {
                MessageBox.Show("Şifre en az 4 karakter olmalıdır.");
                txtSifre.Focus();
                return;
            }

            
            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler birbiriyle uyuşmuyor.");
                txtSifreTekrar.Clear();
                txtSifreTekrar.Focus();
                return;
            }

            try
            {
                
                if (Veritabani.KullaniciVarMi(kullaniciAdi))
                {
                    MessageBox.Show("Bu kullanıcı adı zaten alınmış, başka bir ad seçin.");
                    txtKullaniciAdi.Focus();
                    return;
                }

                
                Veritabani.KullaniciKaydet(kullaniciAdi, sifre);
                MessageBox.Show("Kayıt tamamlandı! Şimdi giriş yapabilirsiniz.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}