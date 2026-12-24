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
        Chart chartLiderlik;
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
            this.DoubleBuffered = true;
            GrafikVeDuzenHazirla();
            TablolariHazirla();
            VerileriYukle();
        }

        private void GrafikVeDuzenHazirla()
        {
            // Ekrana rahat sigacak sekilde tablolarin yuksekligini kisaltip alta Chart ekler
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

                lblGrafikBaslik = new Label();
                lblGrafikBaslik.AutoSize = true;
                lblGrafikBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                lblGrafikBaslik.ForeColor = Color.FromArgb(218, 165, 32);
                lblGrafikBaslik.Location = new Point(12, 8);
                lblGrafikBaslik.Text = "DEDEKTİFLERİN TOPLAM PUAN GRAFİĞİ  (Yeşil: Sen  |  Sarı: Diğer Dedektifler)";
                pnlGrafik.Controls.Add(lblGrafikBaslik);

                chartLiderlik = new Chart();
                chartLiderlik.Name = "chartLiderlik";
                chartLiderlik.BackColor = Color.FromArgb(28, 31, 38);
                chartLiderlik.BorderlineWidth = 0;
                chartLiderlik.Location = new Point(12, 28);
                chartLiderlik.Size = new Size(816, 174);

                ChartArea alan = new ChartArea("AnaAlan");
                alan.BackColor = Color.FromArgb(35, 38, 45);
                alan.AxisX.LabelStyle.ForeColor = Color.FromArgb(225, 228, 235);
                alan.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
                alan.AxisX.LineColor = Color.FromArgb(90, 96, 110);
                alan.AxisX.MajorGrid.Enabled = false;
                alan.AxisX.MajorTickMark.LineColor = Color.FromArgb(90, 96, 110);
                alan.AxisX.Interval = 1;

                alan.AxisY.LabelStyle.ForeColor = Color.FromArgb(185, 190, 200);
                alan.AxisY.LabelStyle.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
                alan.AxisY.LineColor = Color.FromArgb(90, 96, 110);
                alan.AxisY.MajorGrid.LineColor = Color.FromArgb(55, 60, 70);
                alan.AxisY.MajorTickMark.LineColor = Color.FromArgb(90, 96, 110);
                alan.AxisY.Minimum = 0;

                chartLiderlik.ChartAreas.Clear();
                chartLiderlik.ChartAreas.Add(alan);
                chartLiderlik.Legends.Clear();
                chartLiderlik.Titles.Clear();

                Series seri = new Series("Toplam Puan");
                seri.ChartArea = "AnaAlan";
                seri.ChartType = SeriesChartType.Column;
                seri.IsValueShownAsLabel = true;
                seri.LabelForeColor = Color.FromArgb(240, 240, 240);
                seri.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                seri.Color = Color.FromArgb(218, 165, 32);
                seri.ToolTip = "#VALX: #VALY puan";
                seri["PointWidth"] = "0.5";

                chartLiderlik.Series.Clear();
                chartLiderlik.Series.Add(seri);

                pnlGrafik.Controls.Add(chartLiderlik);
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
            Color sari = Color.FromArgb(218, 165, 32);
            ControlPaint.DrawBorder(e.Graphics, kutu.ClientRectangle, sari, ButtonBorderStyle.Solid);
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
            if (chartLiderlik != null && chartLiderlik.Series.IndexOf("Toplam Puan") >= 0)
            {
                seri = chartLiderlik.Series["Toplam Puan"];
                seri.Points.Clear();
            }

            try
            {
                if (aktifKullaniciId > 0)
                {
                    DataTable benimDt = Veritabani.KullaniciSkorlariniGetir(aktifKullaniciId);
                    int toplamPuan = 0;
                    int cozulenSayisi = 0;

                    for (int i = 0; i < benimDt.Rows.Count; i++)
                    {
                        DataRow satir = benimDt.Rows[i];
                        int vakaNo = Convert.ToInt32(satir["VakaNo"]);
                        int puan = Convert.ToInt32(satir["Puan"]);
                        int basarili = Convert.ToInt32(satir["BasariliMi"]);
                        int kalanHak = Convert.ToInt32(satir["KalanHak"]);
                        string tarih = satir["Tarih"].ToString();

                        string durumYazisi = (basarili == 1) ? "Çözüldü" : "Başarısız";
                        toplamPuan = toplamPuan + puan;
                        if (basarili == 1)
                            cozulenSayisi = cozulenSayisi + 1;

                        int sIndex = dgvBenimSkorlar.Rows.Add("Vaka #" + vakaNo, puan, durumYazisi, kalanHak, tarih);

                        if (basarili == 1)
                            dgvBenimSkorlar.Rows[sIndex].Cells[2].Style.ForeColor = Color.FromArgb(100, 200, 130);
                        else
                            dgvBenimSkorlar.Rows[sIndex].Cells[2].Style.ForeColor = Color.FromArgb(220, 100, 100);
                    }

                    lblKendiBaslik.Text = "GEÇMİŞ OYUNLARIM (" + benimDt.Rows.Count + ")";
                    lblOzetBilgi.Text = "Dedektif: " + aktifKullaniciAdi + "  |  Toplam: " + toplamPuan + " Puan  |  Çözülen: " + cozulenSayisi;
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
                    int liderPuan = (satir["ToplamPuan"] == DBNull.Value) ? 0 : Convert.ToInt32(satir["ToplamPuan"]);
                    int cozulen = (satir["CozulenVaka"] == DBNull.Value) ? 0 : Convert.ToInt32(satir["CozulenVaka"]);
                    int oyunSayisi = (satir["ToplamOyun"] == DBNull.Value) ? 0 : Convert.ToInt32(satir["ToplamOyun"]);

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
                        lblGrafikBaslik.Text = "DEDEKTİFLERİN TOPLAM PUAN GRAFİĞİ  (Henüz skor kaydı yok)";
                        chartLiderlik.ChartAreas["AnaAlan"].AxisY.Maximum = 100;
                    }
                    else
                    {
                        lblGrafikBaslik.Text = "DEDEKTİFLERİN TOPLAM PUAN GRAFİĞİ  (Yeşil: Sen  |  Sarı: Diğer Dedektifler)";
                        if (enYuksekPuan == 0)
                            chartLiderlik.ChartAreas["AnaAlan"].AxisY.Maximum = 100;
                        else
                            chartLiderlik.ChartAreas["AnaAlan"].AxisY.Maximum = double.NaN;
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

            StringBuilder r = new StringBuilder();
            r.AppendLine("==========================================");
            r.AppendLine("     SOĞUK DOSYA - GENEL SKOR RAPORU");
            r.AppendLine("==========================================");
            r.AppendLine("Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
            if (aktifKullaniciAdi != "")
                r.AppendLine("Dedektif: " + aktifKullaniciAdi);
            r.AppendLine();

            if (aktifKullaniciId > 0)
            {
                r.AppendLine("--- GEÇMİŞ OYUNLARIM ---");
                for (int i = 0; i < dgvBenimSkorlar.Rows.Count; i++)
                {
                    DataGridViewRow satir = dgvBenimSkorlar.Rows[i];
                    r.AppendLine(
                        satir.Cells[0].Value + " | Puan: " +
                        satir.Cells[1].Value + " | " +
                        satir.Cells[2].Value + " | Kalan Hak: " +
                        satir.Cells[3].Value + " | " +
                        satir.Cells[4].Value);
                }
                r.AppendLine();
            }

            r.AppendLine("--- TÜM DEDEKTİFLER SIRALAMASI ---");
            for (int i = 0; i < dgvLiderlik.Rows.Count; i++)
            {
                DataGridViewRow satir = dgvLiderlik.Rows[i];
                r.AppendLine(
                    satir.Cells[0].Value + " " +
                    satir.Cells[1].Value + " | Toplam Puan: " +
                    satir.Cells[2].Value + " | Çözülen: " +
                    satir.Cells[3].Value + " | Oyun: " +
                    satir.Cells[4].Value);
            }

            try
            {
                File.WriteAllText(sfd.FileName, r.ToString(), Encoding.UTF8);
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