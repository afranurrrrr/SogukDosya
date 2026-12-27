using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SogukDosya
{
    public partial class FrmRapor : Form
    {
        int aktifKullaniciId;
        string aktifKullaniciAdi = "";

        Panel pnlGrafik;
        Label lblGrafikBaslik;
        Label lblDurumBaslik;
        Chart chartLiderlik;
        Chart chartDurum;
        Button btnDisaAktar;

        public FrmRapor()
        {
            InitializeComponent();
        }

        public FrmRapor(int kullaniciId, string kullaniciAdi)
        {
            InitializeComponent();
            aktifKullaniciId = kullaniciId;
            aktifKullaniciAdi = kullaniciAdi;
        }

        private void FrmRapor_Load(object sender, EventArgs e)
        {
            GrafikVeDuzenHazirla();
            TablolariHazirla();
            VerileriYukle();
        }

        private void GrafikVeDuzenHazirla()
        {
            this.ClientSize = new Size(900, 578);
            this.CenterToScreen();

            pnlKendiSkor.Size = new Size(412, 196);
            dgvBenimSkorlar.Size = new Size(388, 150);

            pnlLiderlik.Size = new Size(412, 196);
            dgvLiderlik.Size = new Size(388, 150);

            if (pnlGrafik == null)
            {
                pnlGrafik = new Panel();
                pnlGrafik.BackColor = Color.FromArgb(28, 31, 38);
                pnlGrafik.Location = new Point(30, 302);
                pnlGrafik.Size = new Size(840, 212);
                pnlGrafik.Paint += new PaintEventHandler(this.pnlKutu_Paint);

                // Sol Chart: Toplam puanlar
                lblGrafikBaslik = new Label();
                lblGrafikBaslik.AutoSize = true;
                lblGrafikBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                lblGrafikBaslik.ForeColor = Color.FromArgb(218, 165, 32);
                lblGrafikBaslik.Location = new Point(12, 8);
                lblGrafikBaslik.Text = "TOPLAM PUAN GRAFİĞİ  (Yeşil: Sen  |  Sarı: Diğer)";
                pnlGrafik.Controls.Add(lblGrafikBaslik);

                chartLiderlik = new Chart();
                chartLiderlik.Name = "chartLiderlik";
                chartLiderlik.BackColor = Color.FromArgb(28, 31, 38);
                chartLiderlik.BorderlineWidth = 0;
                chartLiderlik.Location = new Point(12, 28);
                chartLiderlik.Size = new Size(510, 174);

                ChartArea alan = new ChartArea("AnaAlan");
                alan.BackColor = Color.FromArgb(35, 38, 45);
                alan.AxisX.LabelStyle.ForeColor = Color.FromArgb(225, 228, 235);
                alan.AxisX.LineColor = Color.FromArgb(90, 96, 110);
                alan.AxisX.MajorGrid.Enabled = false;
                alan.AxisX.Interval = 1;

                alan.AxisY.LabelStyle.ForeColor = Color.FromArgb(185, 190, 200);
                alan.AxisY.LineColor = Color.FromArgb(90, 96, 110);
                alan.AxisY.MajorGrid.LineColor = Color.FromArgb(55, 60, 70);
                alan.AxisY.Minimum = 0;

                chartLiderlik.ChartAreas.Clear();
                chartLiderlik.ChartAreas.Add(alan);
                chartLiderlik.Legends.Clear();
                chartLiderlik.Titles.Clear();

                Series seri = new Series("Toplam Puan");
                seri.ChartArea = "AnaAlan";
                seri.IsValueShownAsLabel = true;
                seri.LabelForeColor = Color.FromArgb(240, 240, 240);
                seri.Color = Color.FromArgb(218, 165, 32);

                chartLiderlik.Series.Clear();
                chartLiderlik.Series.Add(seri);
                pnlGrafik.Controls.Add(chartLiderlik);

                
                lblDurumBaslik = new Label();
                lblDurumBaslik.AutoSize = true;
                lblDurumBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                lblDurumBaslik.ForeColor = Color.FromArgb(218, 165, 32);
                lblDurumBaslik.Location = new Point(540, 8);
                lblDurumBaslik.Text = "VAKA SONUÇ SAYILARI";
                pnlGrafik.Controls.Add(lblDurumBaslik);

                chartDurum = new Chart();
                chartDurum.Name = "chartDurum";
                chartDurum.BackColor = Color.FromArgb(28, 31, 38);
                chartDurum.BorderlineWidth = 0;
                chartDurum.Location = new Point(538, 28);
                chartDurum.Size = new Size(290, 174);

                ChartArea durumAlan = new ChartArea("DurumAlan");
                durumAlan.BackColor = Color.FromArgb(35, 38, 45);
                durumAlan.AxisX.LabelStyle.ForeColor = Color.FromArgb(225, 228, 235);
                durumAlan.AxisX.LineColor = Color.FromArgb(90, 96, 110);
                durumAlan.AxisX.MajorGrid.Enabled = false;
                durumAlan.AxisX.Interval = 1;

                durumAlan.AxisY.LabelStyle.ForeColor = Color.FromArgb(185, 190, 200);
                durumAlan.AxisY.LineColor = Color.FromArgb(90, 96, 110);
                durumAlan.AxisY.MajorGrid.LineColor = Color.FromArgb(55, 60, 70);
                durumAlan.AxisY.Minimum = 0;

                chartDurum.ChartAreas.Clear();
                chartDurum.ChartAreas.Add(durumAlan);
                chartDurum.Legends.Clear();
                chartDurum.Titles.Clear();

                Series seriDurum = new Series("Durum");
                seriDurum.ChartArea = "DurumAlan";
                seriDurum.IsValueShownAsLabel = true;
                seriDurum.LabelForeColor = Color.FromArgb(240, 240, 240);

                chartDurum.Series.Clear();
                chartDurum.Series.Add(seriDurum);
                pnlGrafik.Controls.Add(chartDurum);

                this.Controls.Add(pnlGrafik);
            }

            if (btnDisaAktar == null)
            {
                btnDisaAktar = new Button();
                btnDisaAktar.BackColor = Color.FromArgb(20, 22, 26);
                btnDisaAktar.Cursor = Cursors.Hand;
                btnDisaAktar.FlatAppearance.BorderColor = Color.FromArgb(100, 200, 130);
                btnDisaAktar.FlatAppearance.BorderSize = 1;
                btnDisaAktar.FlatStyle = FlatStyle.Flat;
                btnDisaAktar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                btnDisaAktar.ForeColor = Color.FromArgb(100, 200, 130);
                btnDisaAktar.Size = new Size(165, 36);
                btnDisaAktar.Text = "RAPORU KAYDET";
                btnDisaAktar.UseVisualStyleBackColor = false;
                btnDisaAktar.Click += btnDisaAktar_Click;
                this.Controls.Add(btnDisaAktar);
            }

            btnYenile.Location = new Point(30, 528);
            btnDisaAktar.Location = new Point(182, 528);
            lblBilgi.Location = new Point(360, 530);
            lblBilgi.Size = new Size(334, 32);
            lblBilgi.Text = "Aktif hesabın vurgulanır. Sıralama toplam puana göredir.";
            btnKapat.Location = new Point(710, 528);
        }

        private void pnlKutu_Paint(object sender, PaintEventArgs e)
        {
            Panel kutu = (Panel)sender;
            Pen kalem = new Pen(Color.FromArgb(218, 165, 32));
            e.Graphics.DrawRectangle(kalem, 0, 0, kutu.Width - 1, kutu.Height - 1);
            kalem.Dispose();
        }

        private void TablolariHazirla()
        {
            TabloStiliUygula(dgvBenimSkorlar);
            TabloStiliUygula(dgvLiderlik);

            dgvBenimSkorlar.Columns.Clear();
            dgvBenimSkorlar.Columns.Add("colVaka", "Vaka");
            dgvBenimSkorlar.Columns.Add("colPuan", "Puan");
            dgvBenimSkorlar.Columns.Add("colDurum", "Durum");
            dgvBenimSkorlar.Columns.Add("colHak", "Hak");
            dgvBenimSkorlar.Columns.Add("colTarih", "Tarih");

            dgvBenimSkorlar.Columns[0].FillWeight = 20f;
            dgvBenimSkorlar.Columns[1].FillWeight = 14f;
            dgvBenimSkorlar.Columns[2].FillWeight = 22f;
            dgvBenimSkorlar.Columns[3].FillWeight = 11f;
            dgvBenimSkorlar.Columns[4].FillWeight = 33f;

            dgvBenimSkorlar.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvBenimSkorlar.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvBenimSkorlar.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvLiderlik.Columns.Clear();
            dgvLiderlik.Columns.Add("colSira", "Sıra");
            dgvLiderlik.Columns.Add("colDedektif", "Dedektif");
            dgvLiderlik.Columns.Add("colToplamPuan", "Puan");
            dgvLiderlik.Columns.Add("colCozulen", "Çözülen");
            dgvLiderlik.Columns.Add("colToplamOyun", "Oyun");

            dgvLiderlik.Columns[0].FillWeight = 12f;
            dgvLiderlik.Columns[1].FillWeight = 34f;
            dgvLiderlik.Columns[2].FillWeight = 18f;
            dgvLiderlik.Columns[3].FillWeight = 18f;
            dgvLiderlik.Columns[4].FillWeight = 18f;

            dgvLiderlik.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLiderlik.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLiderlik.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvLiderlik.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        private void TabloStiliUygula(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = Color.FromArgb(35, 38, 45);
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(55, 60, 70);

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 49, 58);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(218, 165, 32);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 49, 58);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(218, 165, 32);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 30;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.DefaultCellStyle.BackColor = Color.FromArgb(35, 38, 45);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(240, 240, 240);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(60, 66, 78);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 33, 40);
            dgv.RowTemplate.Height = 28;

            dgv.RowHeadersVisible = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AllowUserToResizeColumns = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void VerileriYukle()
        {
            dgvBenimSkorlar.Rows.Clear();
            dgvLiderlik.Rows.Clear();

            Series seri = null;
            if (chartLiderlik != null)
            {
                seri = chartLiderlik.Series["Toplam Puan"];
                seri.Points.Clear();
            }

            Series seriDurum = null;
            if (chartDurum != null)
            {
                seriDurum = chartDurum.Series["Durum"];
                seriDurum.Points.Clear();
            }

            int kendiCozulen = 0;
            int kendiBasarisiz = 0;
            int genelCozulen = 0;
            int genelBasarisiz = 0;

            try
            {
                if (aktifKullaniciId > 0)
                {
                    DataTable benimDt = Veritabani.KullaniciSkorlariniGetir(aktifKullaniciId);
                    int toplamPuan = 0;

                    for (int i = 0; i < benimDt.Rows.Count; i++)
                    {
                        DataRow satir = benimDt.Rows[i];
                        int vakaNo = Convert.ToInt32(satir["VakaNo"]);
                        int puan = Convert.ToInt32(satir["Puan"]);
                        int basarili = Convert.ToInt32(satir["BasariliMi"]);
                        int kalanHak = Convert.ToInt32(satir["KalanHak"]);
                        string tarih = satir["Tarih"].ToString();

                        string durumYazisi = "Başarısız";
                        if (basarili == 1)
                        {
                            durumYazisi = "Çözüldü";
                            kendiCozulen = kendiCozulen + 1;
                        }
                        else
                        {
                            kendiBasarisiz = kendiBasarisiz + 1;
                        }

                        toplamPuan = toplamPuan + puan;

                        int sIndex = dgvBenimSkorlar.Rows.Add("Vaka #" + vakaNo, puan, durumYazisi, kalanHak, tarih);

                        if (basarili == 1)
                            dgvBenimSkorlar.Rows[sIndex].Cells[2].Style.ForeColor = Color.FromArgb(100, 200, 130);
                        else
                            dgvBenimSkorlar.Rows[sIndex].Cells[2].Style.ForeColor = Color.FromArgb(220, 100, 100);
                    }

                    lblKendiBaslik.Text = "GEÇMİŞ OYUNLARIM (" + benimDt.Rows.Count + ")";
                    lblOzetBilgi.Text = "Dedektif: " + aktifKullaniciAdi + "  |  Toplam: " + toplamPuan + " Puan  |  Çözülen: " + kendiCozulen;
                }
                else
                {
                    lblKendiBaslik.Text = "GEÇMİŞ OYUNLARIM";
                    lblOzetBilgi.Text = "Tüm Dedektiflerin Sıralaması";
                }

                DataTable liderDt = Veritabani.LiderlikTablosuGetir();
                int enYuksekPuan = 0;

                for (int i = 0; i < liderDt.Rows.Count; i++)
                {
                    DataRow satir = liderDt.Rows[i];
                    int sira = i + 1;
                    string ad = satir["KullaniciAdi"].ToString();

                    int liderPuan = 0;
                    if (satir["ToplamPuan"] != DBNull.Value)
                        liderPuan = Convert.ToInt32(satir["ToplamPuan"]);

                    int cozulen = 0;
                    if (satir["CozulenVaka"] != DBNull.Value)
                        cozulen = Convert.ToInt32(satir["CozulenVaka"]);

                    int oyunSayisi = 0;
                    if (satir["ToplamOyun"] != DBNull.Value)
                        oyunSayisi = Convert.ToInt32(satir["ToplamOyun"]);

                    int basarisizSayi = oyunSayisi - cozulen;
                    if (basarisizSayi < 0)
                        basarisizSayi = 0;

                    genelCozulen = genelCozulen + cozulen;
                    genelBasarisiz = genelBasarisiz + basarisizSayi;

                    if (liderPuan > enYuksekPuan)
                        enYuksekPuan = liderPuan;

                    int sIndex = dgvLiderlik.Rows.Add("#" + sira, ad, liderPuan, cozulen, oyunSayisi);

                    if (aktifKullaniciAdi != "" && ad == aktifKullaniciAdi)
                    {
                        dgvLiderlik.Rows[sIndex].DefaultCellStyle.BackColor = Color.FromArgb(52, 48, 34);
                        dgvLiderlik.Rows[sIndex].DefaultCellStyle.ForeColor = Color.FromArgb(245, 220, 130);
                    }
                    else if (sira == 1)
                    {
                        dgvLiderlik.Rows[sIndex].Cells[0].Style.ForeColor = Color.FromArgb(218, 165, 32);
                    }

                    if (seri != null)
                    {
                        int pIndex = seri.Points.AddXY(ad, liderPuan);
                        if (aktifKullaniciAdi != "" && ad == aktifKullaniciAdi)
                            seri.Points[pIndex].Color = Color.FromArgb(100, 200, 130);
                        else
                            seri.Points[pIndex].Color = Color.FromArgb(218, 165, 32);
                    }
                }

                if (chartLiderlik != null)
                {
                    if (liderDt.Rows.Count == 0)
                    {
                        lblGrafikBaslik.Text = "TOPLAM PUAN GRAFİĞİ  (Henüz skor kaydı yok)";
                        chartLiderlik.ChartAreas["AnaAlan"].AxisY.Maximum = 100;
                    }
                    else if (enYuksekPuan == 0)
                    {
                        lblGrafikBaslik.Text = "TOPLAM PUAN GRAFİĞİ  (Yeşil: Sen  |  Sarı: Diğer)";
                        chartLiderlik.ChartAreas["AnaAlan"].AxisY.Maximum = 100;
                    }
                    else
                    {
                        lblGrafikBaslik.Text = "TOPLAM PUAN GRAFİĞİ  (Yeşil: Sen  |  Sarı: Diğer)";
                        chartLiderlik.ChartAreas["AnaAlan"].AxisY.Maximum = enYuksekPuan + 50;
                    }
                }

                if (seriDurum != null && chartDurum != null)
                {
                    int gosterCozulen = genelCozulen;
                    int gosterBasarisiz = genelBasarisiz;

                    if (aktifKullaniciId > 0)
                    {
                        gosterCozulen = kendiCozulen;
                        gosterBasarisiz = kendiBasarisiz;
                        lblDurumBaslik.Text = "VAKA SONUÇ SAYILARIM";
                    }
                    else
                    {
                        lblDurumBaslik.Text = "GENEL VAKA SONUÇLARI";
                    }

                    ChartArea durumAlan = chartDurum.ChartAreas["DurumAlan"];

                    if (gosterCozulen == 0 && gosterBasarisiz == 0)
                    {
                        int pBos = seriDurum.Points.AddXY("Kayıt Yok", 0);
                        seriDurum.Points[pBos].Color = Color.FromArgb(70, 75, 85);
                        durumAlan.AxisY.Maximum = 5;
                        durumAlan.AxisY.Interval = 1;
                    }
                    else
                    {
                        int pCoz = seriDurum.Points.AddXY("Çözüldü", gosterCozulen);
                        seriDurum.Points[pCoz].Color = Color.FromArgb(100, 200, 130);

                        int pBas = seriDurum.Points.AddXY("Başarısız", gosterBasarisiz);
                        seriDurum.Points[pBas].Color = Color.FromArgb(220, 100, 100);

                        int maxDurum = gosterCozulen;
                        if (gosterBasarisiz > maxDurum)
                            maxDurum = gosterBasarisiz;

                        int ustSinir = maxDurum + 1;
                        if (ustSinir < 2)
                            ustSinir = 2;

                        durumAlan.AxisY.Maximum = ustSinir;
                        if (ustSinir <= 10)
                            durumAlan.AxisY.Interval = 1;
                        else
                            durumAlan.AxisY.Interval = 0;
                    }
                }

                lblLiderlikBaslik.Text = "TÜM DEDEKTİFLER SIRALAMASI (" + liderDt.Rows.Count + ")";
                dgvBenimSkorlar.ClearSelection();
                dgvLiderlik.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor verileri alınamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "Skor ve Sıralama Raporunu Kaydet";
            sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
            sfd.FileName = "SogukDosya_GenelRapor.txt";

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            string r = "";
            r = r + "==========================================\r\n";
            r = r + "     SOĞUK DOSYA - GENEL SKOR RAPORU\r\n";
            r = r + "==========================================\r\n";
            r = r + "Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "\r\n";
            if (aktifKullaniciAdi != "")
                r = r + "Dedektif: " + aktifKullaniciAdi + "\r\n";
            r = r + "\r\n";

            if (aktifKullaniciId > 0)
            {
                r = r + "--- GEÇMİŞ OYUNLARIM ---\r\n";
                for (int i = 0; i < dgvBenimSkorlar.Rows.Count; i++)
                {
                    DataGridViewRow satir = dgvBenimSkorlar.Rows[i];
                    r = r +
                        satir.Cells[0].Value + " | Puan: " +
                        satir.Cells[1].Value + " | " +
                        satir.Cells[2].Value + " | Kalan Hak: " +
                        satir.Cells[3].Value + " | " +
                        satir.Cells[4].Value + "\r\n";
                }
                r = r + "\r\n";
            }

            r = r + "--- TÜM DEDEKTİFLER SIRALAMASI ---\r\n";
            for (int i = 0; i < dgvLiderlik.Rows.Count; i++)
            {
                DataGridViewRow satir = dgvLiderlik.Rows[i];
                r = r +
                    satir.Cells[0].Value + " " +
                    satir.Cells[1].Value + " | Toplam Puan: " +
                    satir.Cells[2].Value + " | Çözülen: " +
                    satir.Cells[3].Value + " | Oyun: " +
                    satir.Cells[4].Value + "\r\n";
            }

            try
            {
                File.WriteAllText(sfd.FileName, r, Encoding.UTF8);
                MessageBox.Show("Genel skor raporu kaydedildi:\n" + sfd.FileName, "Rapor Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}