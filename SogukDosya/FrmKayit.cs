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
            // Sifre kutulari noktali gorunsun ve Enter ile kayit olsun
            txtSifre.UseSystemPasswordChar = true;
            txtSifreTekrar.UseSystemPasswordChar = true;
            this.AcceptButton = btnKaydet;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;

            // Bos alan kontrolu
            if (kullaniciAdi == "" || sifre == "" || sifreTekrar == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            // Kullanici adi en az 3 karakter olsun
            if (kullaniciAdi.Length < 3)
            {
                MessageBox.Show("Kullanıcı adı en az 3 karakter olmalıdır.");
                txtKullaniciAdi.Focus();
                return;
            }

            // Sifre en az 4 karakter olsun
            if (sifre.Length < 4)
            {
                MessageBox.Show("Şifre en az 4 karakter olmalıdır.");
                txtSifre.Focus();
                return;
            }

            // Iki sifre ayni mi kontrolu
            if (sifre != sifreTekrar)
            {
                MessageBox.Show("Şifreler birbiriyle uyuşmuyor.");
                txtSifreTekrar.Clear();
                txtSifreTekrar.Focus();
                return;
            }

            try
            {
                // Ayni isimde kullanici var mi kontrol et
                if (Veritabani.KullaniciVarMi(kullaniciAdi))
                {
                    MessageBox.Show("Bu kullanıcı adı zaten alınmış, başka bir ad seçin.");
                    txtKullaniciAdi.Focus();
                    return;
                }

                // Veritabanina kaydet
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