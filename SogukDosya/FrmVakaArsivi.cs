using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SogukDosya
{
    public partial class FrmVakaArsivi : Form
    {
        int aktifKullaniciId;
        string aktifKullaniciAdi;

        // 1..6 numarali vakalarin cozulme durumu ve en yuksek puani
        bool[] cozulduMu = new bool[7];
        int[] vakaPuan = new int[7];

        public FrmVakaArsivi()
        {
            InitializeComponent();
        }

        public FrmVakaArsivi(int kullaniciId, string kullaniciAdi)
        {
            InitializeComponent();
            aktifKullaniciId = kullaniciId;
            aktifKullaniciAdi = kullaniciAdi;

            OyuncuBilgisiniGuncelle();
            this.DoubleBuffered = true;
        }

        private void FrmVakaArsivi_Load(object sender, EventArgs e)
        {
            OyuncuBilgisiniGuncelle();
            this.DoubleBuffered = true;
        }

        private void OyuncuBilgisiniGuncelle()
        {
            if (aktifKullaniciId <= 0)
                return;

            for (int i = 0; i < cozulduMu.Length; i++)
            {
                cozulduMu[i] = false;
                vakaPuan[i] = 0;
            }

            int toplamPuan = 0;

            try
            {
                DataTable skorlar = Veritabani.KullaniciSkorlariniGetir(aktifKullaniciId);
                for (int i = 0; i < skorlar.Rows.Count; i++)
                {
                    int vakaNo = Convert.ToInt32(skorlar.Rows[i]["VakaNo"]);
                    int puan = Convert.ToInt32(skorlar.Rows[i]["Puan"]);
                    int basarili = Convert.ToInt32(skorlar.Rows[i]["BasariliMi"]);

                    toplamPuan = toplamPuan + puan;

                    if (vakaNo >= 1 && vakaNo <= 6 && basarili == 1)
                    {
                        cozulduMu[vakaNo] = true;
                        if (puan > vakaPuan[vakaNo])
                            vakaPuan[vakaNo] = puan;
                    }
                }
            }
            catch
            {
                toplamPuan = 0;
            }

            lblOyuncuBilgi.Text = "Dedektif: " + aktifKullaniciAdi + "  |  Toplam Puan: " + toplamPuan;

            KartDurumuAyarla(btnVaka1, lblPuan1, 1, 100);
            KartDurumuAyarla(btnVaka2, lblPuan2, 2, 150);
            KartDurumuAyarla(btnVaka3, lblPuan3, 3, 200);
            KartDurumuAyarla(btnVaka4, lblPuan4, 4, 150);
            KartDurumuAyarla(btnVaka5, lblPuan5, 5, 200);
            KartDurumuAyarla(btnVaka6, lblPuan6, 6, 250);
        }

        private void KartDurumuAyarla(Button btn, Label lblPuan, int vakaNo, int tabanPuan)
        {
            if (cozulduMu[vakaNo])
            {
                lblPuan.ForeColor = Color.FromArgb(100, 200, 130);
                lblPuan.Text = "Kazanılan: " + vakaPuan[vakaNo] + " Puan";

                btn.Text = "ÇÖZÜLDÜ ✓";
                btn.BackColor = Color.FromArgb(28, 42, 34);
                btn.ForeColor = Color.FromArgb(100, 200, 130);
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.FromArgb(100, 200, 130);
            }
            else
            {
                lblPuan.ForeColor = Color.FromArgb(165, 170, 180);
                lblPuan.Text = "Taban Puan: " + tabanPuan;

                btn.Text = "DOSYAYI AÇ";
                btn.BackColor = Color.FromArgb(218, 165, 32);
                btn.ForeColor = Color.FromArgb(18, 20, 24);
                btn.FlatAppearance.BorderSize = 0;
            }
        }

        private void pnlVaka_Paint(object sender, PaintEventArgs e)
        {
            Panel seciliPanel = (Panel)sender;
            Color sari = Color.FromArgb(218, 165, 32);
            ControlPaint.DrawBorder(e.Graphics, seciliPanel.ClientRectangle, sari, ButtonBorderStyle.Solid);
        }

        private void VakaAc(int vakaNo)
        {
            if (cozulduMu[vakaNo])
            {
                DialogResult cevap = MessageBox.Show(
                    "Bu vakayı zaten çözdün (" + vakaPuan[vakaNo] + " puan). Tekrar puan kazanılamaz.\n\n" +
                    "Yine de dosyayı inceleme modunda açmak ister misin?",
                    "Dosya Çözüldü",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (cevap != DialogResult.Yes)
                    return;
            }

            FrmDelilPanosu oyun = new FrmDelilPanosu(aktifKullaniciId, aktifKullaniciAdi, vakaNo);
            oyun.Show();
            this.Hide();
        }

        private void btnVaka1_Click(object sender, EventArgs e)
        {
            VakaAc(1);
        }

        private void btnVaka2_Click(object sender, EventArgs e)
        {
            VakaAc(2);
        }

        private void btnVaka3_Click(object sender, EventArgs e)
        {
            VakaAc(3);
        }

        private void btnVaka4_Click(object sender, EventArgs e)
        {
            VakaAc(4);
        }

        private void btnVaka5_Click(object sender, EventArgs e)
        {
            VakaAc(5);
        }

        private void btnVaka6_Click(object sender, EventArgs e)
        {
            VakaAc(6);
        }

        private void btnRapor_Click(object sender, EventArgs e)
        {
            FrmRapor rapor = new FrmRapor(aktifKullaniciId, aktifKullaniciAdi);
            rapor.ShowDialog();
            OyuncuBilgisiniGuncelle();
        }

        private void btnOturumKapat_Click(object sender, EventArgs e)
        {
            FrmGiris giris = new FrmGiris();
            giris.Show();
            this.Close();
        }

        private void mnuRapor_Click(object sender, EventArgs e)
        {
            btnRapor_Click(sender, e);
        }

        private void mnuOturumKapat_Click(object sender, EventArgs e)
        {
            btnOturumKapat_Click(sender, e);
        }

        private void mnuCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnuNasilOynanir_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "SOĞUK DOSYA - NASIL OYNANIR?\n\n" +
                "1. Arşivdeki 6 vakadan birini seçip 'DOSYAYI AÇ' butonuna basın.\n" +
                "2. Tüm şüpheli ifadeleri ve 'SAATLİK GRAFİK' baştan açıktır.\n" +
                "3. İlerleyen seviyelerde delil sayısı artar; ücretsiz delil hakkı bitince puan karşılığı ek delil açabilirsiniz.\n" +
                "4. Hızlı çözüm ek hız bonusu kazandırır; her vakadan bir kez puan alınır.\n" +
                "5. Oyun sonunda 'RAPORU KAYDET' ile vaka raporunu .txt olarak kaydedebilirsiniz.",
                "Nasıl Oynanır?",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}