using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SogukDosya
{
    public partial class FrmDelilPanosu : Form
    {
        int aktifKullaniciId;
        string aktifKullaniciAdi;
        int seciliVakaNo;

        string vakaBaslik = "";
        string vakaZorluk = "";
        string vakaOzet = "";
        string gercekSuclu = "";
        string cozumMetni = "";

        
        List<string> delilBasliklari = new List<string>();
        List<string> delilDetaylari = new List<string>();
        List<bool> delilAcildi = new List<bool>();
        List<string> supheliAdlari = new List<string>();
        List<string> supheliMeslekleri = new List<string>();
        List<string> supheliIfadeleri = new List<string>();

        
        int grafikBaslangicDk = 0;
        int grafikBitisDk = 60;
        bool geceYarisiGeciyor = false;
        int olayBaslangicDk = -1;
        int olayBitisDk = -1;
        string olayAciklama = "";
        List<HareketKaydi> hareketKayitlari = new List<HareketKaydi>();

        int kalanHak = 2;
        int kalanDelilHak = -1; 
        int ekDelilCeza = 0;
        int ekDelilSayisi = 0;
        int toplamCeza = 0;
        bool oyunBitti = false;
        bool zatenCozuldu = false;
        bool listeGuncelleniyor = false;

        
        int kayitliEnYuksekPuan = 0;
        int sonTabanPuan = 0;
        int sonHizBonusu = 0;
        int sonKazanilanPuan = 0;
        string sonSecilenSuclu = "";
        string sonDurumYazisi = "";

        
        Button btnGrafik;
        Button btnRaporKaydet;
        Form acikGrafikForm;

        Timer sureTimer = new Timer();
        int gecenSaniye = 0;

        class HareketKaydi
        {
            public string SupheliAdi;
            public string BaslangicSaat;
            public string BitisSaat;
            public int BaslangicDk;
            public int BitisDk;
            public string Konum;
            public string Tur; 
        }

        public FrmDelilPanosu()
        {
            InitializeComponent();
        }

        public FrmDelilPanosu(int kullaniciId, string kullaniciAdi, int vakaNo)
        {
            InitializeComponent();
            aktifKullaniciId = kullaniciId;
            aktifKullaniciAdi = kullaniciAdi;
            seciliVakaNo = vakaNo;
        }

        private void FrmDelilPanosu_Load(object sender, EventArgs e)
        {
            EkButonlariHazirla();

            if (seciliVakaNo == 0)
                return;

            this.Text = "Soğuk Dosya - Vaka #" + seciliVakaNo + " (" + aktifKullaniciAdi + ")";
            this.FormClosing += FrmDelilPanosu_FormClosing;

            zatenCozuldu = VakaDahaOnceCozulduMu();

            if (zatenCozuldu)
                lblIpucu.Text = "Çözülmüş dosya (inceleme modu). Yeni puan eklenmez; raporu kaydedebilirsin.";
            else
                lblIpucu.Text = "1 dk altı +60  |  2 dk altı +40  |  3 dk altı +20  (2. tahminde yarım puan)";

            if (VakayiYukle() && !zatenCozuldu)
            {
                sureTimer.Interval = 1000;
                sureTimer.Tick += sureTimer_Tick;
                sureTimer.Start();
            }

            RaporButonunuGuncelle();
        }

        private void EkButonlariHazirla()
        {
            lblDurum.Location = new Point(380, 44);
            lblDurum.Size = new Size(490, 22);
            lblDurum.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);

            btnGeriDon.Location = new Point(30, 488);
            btnGeriDon.Size = new Size(150, 36);
            btnGeriDon.Text = "← VAKA ARŞİVİ";

            if (btnGrafik == null)
            {
                btnGrafik = new Button();
                btnGrafik.BackColor = Color.FromArgb(20, 22, 26);
                btnGrafik.Cursor = Cursors.Hand;
                btnGrafik.FlatAppearance.BorderColor = Color.FromArgb(218, 165, 32);
                btnGrafik.FlatAppearance.BorderSize = 1;
                btnGrafik.FlatStyle = FlatStyle.Flat;
                btnGrafik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                btnGrafik.ForeColor = Color.FromArgb(218, 165, 32);
                btnGrafik.Location = new Point(192, 488);
                btnGrafik.Size = new Size(150, 36);
                btnGrafik.Text = "SAATLİK GRAFİK";
                btnGrafik.UseVisualStyleBackColor = false;
                btnGrafik.Click += btnGrafik_Click;
                this.Controls.Add(btnGrafik);
            }

            if (btnRaporKaydet == null)
            {
                btnRaporKaydet = new Button();
                btnRaporKaydet.Cursor = Cursors.Hand;
                btnRaporKaydet.FlatAppearance.BorderSize = 1;
                btnRaporKaydet.FlatStyle = FlatStyle.Flat;
                btnRaporKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                btnRaporKaydet.Location = new Point(354, 488);
                btnRaporKaydet.Size = new Size(155, 36);
                btnRaporKaydet.Text = "RAPORU KAYDET";
                btnRaporKaydet.UseVisualStyleBackColor = false;
                btnRaporKaydet.Click += btnRaporKaydet_Click;
                this.Controls.Add(btnRaporKaydet);
            }

            lblIpucu.Location = new Point(520, 488);
            lblIpucu.Size = new Size(350, 36);
            lblIpucu.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular);
            lblIpucu.TextAlign = ContentAlignment.MiddleRight;
        }

        private void RaporButonunuGuncelle()
        {
            if (btnRaporKaydet == null)
                return;

            bool acik = oyunBitti || zatenCozuldu;
            btnRaporKaydet.Enabled = acik;

            if (acik)
            {
                btnRaporKaydet.BackColor = Color.FromArgb(20, 22, 26);
                btnRaporKaydet.ForeColor = Color.FromArgb(100, 200, 130);
                btnRaporKaydet.FlatAppearance.BorderColor = Color.FromArgb(100, 200, 130);
            }
            else
            {
                btnRaporKaydet.BackColor = Color.FromArgb(28, 31, 38);
                btnRaporKaydet.ForeColor = Color.FromArgb(110, 115, 125);
                btnRaporKaydet.FlatAppearance.BorderColor = Color.FromArgb(70, 75, 85);
            }
        }

        private bool VakaDahaOnceCozulduMu()
        {
            if (aktifKullaniciId <= 0)
                return false;

            bool bulundu = false;
            kayitliEnYuksekPuan = 0;

            try
            {
                DataTable skorlar = Veritabani.KullaniciSkorlariniGetir(aktifKullaniciId);
                for (int i = 0; i < skorlar.Rows.Count; i++)
                {
                    int vakaNo = Convert.ToInt32(skorlar.Rows[i]["VakaNo"]);
                    int puan = Convert.ToInt32(skorlar.Rows[i]["Puan"]);
                    int basarili = Convert.ToInt32(skorlar.Rows[i]["BasariliMi"]);

                    if (vakaNo == seciliVakaNo && basarili == 1)
                    {
                        bulundu = true;
                        if (puan > kayitliEnYuksekPuan)
                            kayitliEnYuksekPuan = puan;
                    }
                }
            }
            catch
            {
                return false;
            }

            return bulundu;
        }

        private void FrmDelilPanosu_FormClosing(object sender, FormClosingEventArgs e)
        {
            sureTimer.Stop();
            sureTimer.Dispose();
        }

        private void sureTimer_Tick(object sender, EventArgs e)
        {
            gecenSaniye = gecenSaniye + 1;
            DurumMetniniGuncelle();
        }

        private string SureyiFormatla(int saniye)
        {
            int dakika = saniye / 60;
            int kalan = saniye % 60;
            return dakika.ToString("00") + ":" + kalan.ToString("00");
        }

        private int DakikayaCevir(string saat)
        {
            string[] p = saat.Trim().Split(':');
            int sa = Convert.ToInt32(p[0]);
            int dk = Convert.ToInt32(p[1]);
            return sa * 60 + dk;
        }

        private int SaatNormalizeEt(int dk)
        {
            if (geceYarisiGeciyor && dk < grafikBaslangicDk)
                return dk + 1440;
            return dk;
        }

        private void DurumMetniniGuncelle()
        {
            if (oyunBitti)
                return;

            if (zatenCozuldu)
            {
                lblDurum.ForeColor = Color.FromArgb(100, 200, 130);
                lblDurum.Text = vakaZorluk + "  |  ÇÖZÜLDÜ (İnceleme)";
                lblDelillerBaslik.Text = "DELİLLER (Tümü Açık)";
                return;
            }

            string delilYazi;
            if (kalanDelilHak == -1)
            {
                delilYazi = "Delil: Sınırsız";
                lblDelillerBaslik.Text = "DELİLLER (Tümü Açık)";
            }
            else if (kalanDelilHak > 0)
            {
                delilYazi = "Ücretsiz: " + kalanDelilHak;
                lblDelillerBaslik.Text = "DELİLLER (Ücretsiz: " + kalanDelilHak + ")";
            }
            else
            {
                delilYazi = "Ek: -" + ekDelilCeza + "P";
                if (toplamCeza > 0)
                    delilYazi = delilYazi + " (-" + toplamCeza + ")";
                lblDelillerBaslik.Text = "DELİLLER (Ek: -" + ekDelilCeza + "P)";
            }

            lblDurum.ForeColor = Color.FromArgb(218, 165, 32);
            lblDurum.Text = vakaZorluk + "  |  Hak: " + kalanHak + "  |  " + delilYazi + "  |  " + SureyiFormatla(gecenSaniye);
        }

        private int HizBonusuHesapla(int saniye)
        {
            if (saniye <= 60)
                return 60;
            else if (saniye <= 120)
                return 40;
            else if (saniye <= 180)
                return 20;
            else
                return 0;
        }

        private int TabanPuanBul()
        {
            if (vakaZorluk == "Orta")
                return 150;
            else if (vakaZorluk == "Zor")
                return 200;
            else if (vakaZorluk == "Uzman")
                return 250;
            else
                return 100;
        }

        private void pnlKutu_Paint(object sender, PaintEventArgs e)
        {
            Panel kutu = (Panel)sender;
            Pen kalem = new Pen(Color.FromArgb(218, 165, 32));
            e.Graphics.DrawRectangle(kalem, 0, 0, kutu.Width - 1, kutu.Height - 1);
            kalem.Dispose();
        }

        private bool VakayiYukle()
        {
            string dosyaYolu = Path.Combine(Application.StartupPath, "Vakalar", "vaka" + seciliVakaNo + ".txt");

            if (!File.Exists(dosyaYolu))
            {
                MessageBox.Show(
                    "Vaka dosyası bulunamadı:\n" + dosyaYolu +
                    "\n\nÇözüm Gezgini'nde .txt dosyalarının 'Çıkış Dizinine Kopyala' ayarını 'Daha yeniyse kopyala' yap.",
                    "Dosya Eksik",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }

            lstDeliller.Items.Clear();
            lstSupheliler.Items.Clear();
            cmbSuclu.Items.Clear();
            delilBasliklari.Clear();
            delilDetaylari.Clear();
            delilAcildi.Clear();
            supheliAdlari.Clear();
            supheliMeslekleri.Clear();
            supheliIfadeleri.Clear();
            hareketKayitlari.Clear();
            olayBaslangicDk = -1;
            olayBitisDk = -1;
            olayAciklama = "";
            ekDelilSayisi = 0;
            toplamCeza = 0;

            string[] satirlar = File.ReadAllLines(dosyaYolu, Encoding.UTF8);

            for (int i = 0; i < satirlar.Length; i++)
            {
                string satir = satirlar[i].Trim();
                if (satir == "")
                    continue;

                string[] parcalar = satir.Split('|');

                if (parcalar[0] == "BASLIK" && parcalar.Length >= 2)
                {
                    vakaBaslik = parcalar[1].Trim();
                    lblBaslik.Text = vakaBaslik;
                }
                else if (parcalar[0] == "ZORLUK" && parcalar.Length >= 2)
                {
                    vakaZorluk = parcalar[1].Trim();
                }
                else if (parcalar[0] == "OZET" && parcalar.Length >= 2)
                {
                    vakaOzet = parcalar[1].Trim();
                    lblOzet.Text = vakaOzet;
                }
                else if (parcalar[0] == "GRAFIK" && parcalar.Length >= 3)
                {
                    grafikBaslangicDk = DakikayaCevir(parcalar[1]);
                    grafikBitisDk = DakikayaCevir(parcalar[2]);
                    geceYarisiGeciyor = (grafikBitisDk < grafikBaslangicDk);
                    if (geceYarisiGeciyor)
                        grafikBitisDk = grafikBitisDk + 1440;
                }
                else if (parcalar[0] == "OLAY" && parcalar.Length >= 4)
                {
                    olayBaslangicDk = SaatNormalizeEt(DakikayaCevir(parcalar[1]));
                    olayBitisDk = SaatNormalizeEt(DakikayaCevir(parcalar[2]));
                    olayAciklama = parcalar[3].Trim();
                }
                else if (parcalar[0] == "DELIL" && parcalar.Length >= 3)
                {
                    delilBasliklari.Add(parcalar[1].Trim());
                    delilDetaylari.Add(parcalar[2].Trim());
                }
                else if (parcalar[0] == "SUPHELI" && parcalar.Length >= 4)
                {
                    string ad = parcalar[1].Trim();
                    string meslek = parcalar[2].Trim();
                    string ifade = parcalar[3].Trim();
                    supheliAdlari.Add(ad);
                    supheliMeslekleri.Add(meslek);
                    supheliIfadeleri.Add(ifade);
                    lstSupheliler.Items.Add(ad + " (" + meslek + ")");
                    cmbSuclu.Items.Add(ad);
                }
                else if (parcalar[0] == "HAREKET" && parcalar.Length >= 6)
                {
                    HareketKaydi kayit = new HareketKaydi();
                    kayit.SupheliAdi = parcalar[1].Trim();
                    kayit.BaslangicSaat = parcalar[2].Trim();
                    kayit.BitisSaat = parcalar[3].Trim();
                    kayit.BaslangicDk = SaatNormalizeEt(DakikayaCevir(kayit.BaslangicSaat));
                    kayit.BitisDk = SaatNormalizeEt(DakikayaCevir(kayit.BitisSaat));
                    kayit.Konum = parcalar[4].Trim();
                    kayit.Tur = parcalar[5].Trim();
                    hareketKayitlari.Add(kayit);
                }
                else if (parcalar[0] == "SUCLU" && parcalar.Length >= 2)
                {
                    gercekSuclu = parcalar[1].Trim();
                }
                else if (parcalar[0] == "COZUM" && parcalar.Length >= 2)
                {
                    cozumMetni = parcalar[1].Trim();
                }
            }

            if (vakaZorluk == "Kolay")
            {
                kalanDelilHak = -1;
                ekDelilCeza = 0;
            }
            else if (vakaZorluk == "Orta")
            {
                kalanDelilHak = 4;
                ekDelilCeza = 20;
            }
            else if (vakaZorluk == "Zor")
            {
                kalanDelilHak = 4;
                ekDelilCeza = 25;
            }
            else if (vakaZorluk == "Uzman")
            {
                kalanDelilHak = 4;
                ekDelilCeza = 25;
            }
            else
            {
                kalanDelilHak = 4;
                ekDelilCeza = 20;
            }

            bool bastanAcik = (kalanDelilHak == -1) || zatenCozuldu;

            listeGuncelleniyor = true;
            for (int i = 0; i < delilBasliklari.Count; i++)
            {
                delilAcildi.Add(bastanAcik);
                string onek = "";
                if (!bastanAcik)
                    onek = "[Kilitli] ";
                lstDeliller.Items.Add(onek + delilBasliklari[i]);
            }
            listeGuncelleniyor = false;

            lblSuphelilerBaslik.Text = "ŞÜPHELİLER (Tümü Açık)";

            if (!bastanAcik)
                txtDetay.Text = "Bu seviyede seçtiğin 4 delil ücretsizdir.\r\n" +
                                "Sonraki her ek delil -" + ekDelilCeza + " puan olarak bu vakanın ödülünden düşülür.\r\n\r\n" +
                                "Tüm şüpheli ifadeleri ve SAATLİK GRAFİK baştan açıktır.";
            else
                txtDetay.Text = "Bir delil veya şüpheli seçerek detayları okuyabilirsin.";

            lblDosyaNo.Text = "VAKA DOSYASI #00" + seciliVakaNo;
            DurumMetniniGuncelle();
            return true;
        }

        private void TumDelilleriAc()
        {
            listeGuncelleniyor = true;
            for (int i = 0; i < delilBasliklari.Count; i++)
            {
                delilAcildi[i] = true;
                lstDeliller.Items[i] = delilBasliklari[i];
            }
            listeGuncelleniyor = false;
            lblDelillerBaslik.Text = "DELİLLER (Tümü Açık)";
        }

        private void lstDeliller_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listeGuncelleniyor || lstDeliller.SelectedIndex == -1)
                return;

            int sira = lstDeliller.SelectedIndex;

            if (!delilAcildi[sira] && !oyunBitti && !zatenCozuldu)
            {
                if (kalanDelilHak > 0)
                {
                    DialogResult onay = MessageBox.Show(
                        delilBasliklari[sira] + " delilini incelemek istiyor musun?\n" +
                        "1 ücretsiz hak kullanılacak. (Kalan ücretsiz: " + kalanDelilHak + ")",
                        "Delil İnceleme",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (onay != DialogResult.Yes)
                    {
                        listeGuncelleniyor = true;
                        lstDeliller.SelectedIndex = -1;
                        listeGuncelleniyor = false;
                        return;
                    }

                    kalanDelilHak = kalanDelilHak - 1;
                    delilAcildi[sira] = true;

                    listeGuncelleniyor = true;
                    lstDeliller.Items[sira] = "[Açık] " + delilBasliklari[sira];
                    listeGuncelleniyor = false;

                    DurumMetniniGuncelle();
                }
                else
                {
                    DialogResult onay = MessageBox.Show(
                        "Ücretsiz delil hakkın bitti!\n\n" +
                        delilBasliklari[sira] + " delilini -" + ekDelilCeza + " puan karşılığında açmak istiyor musun?\n" +
                        "(Bu kesinti yalnızca bu vakanın ödülünden düşülür, toplam puanın eksiye düşmez.\n" +
                        "Şu ana kadarki kesinti: -" + toplamCeza + " puan)",
                        "Ek Delil (-" + ekDelilCeza + " Puan)",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (onay != DialogResult.Yes)
                    {
                        listeGuncelleniyor = true;
                        lstDeliller.SelectedIndex = -1;
                        listeGuncelleniyor = false;
                        return;
                    }

                    ekDelilSayisi = ekDelilSayisi + 1;
                    toplamCeza = toplamCeza + ekDelilCeza;
                    delilAcildi[sira] = true;

                    listeGuncelleniyor = true;
                    lstDeliller.Items[sira] = "[Ek -" + ekDelilCeza + "P] " + delilBasliklari[sira];
                    listeGuncelleniyor = false;

                    DurumMetniniGuncelle();
                }
            }

            listeGuncelleniyor = true;
            lstSupheliler.SelectedIndex = -1;
            listeGuncelleniyor = false;

            lblDetayBaslik.Text = "DELİL: " + delilBasliklari[sira];
            txtDetay.Text = delilDetaylari[sira];
        }

        private void lstSupheliler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listeGuncelleniyor || lstSupheliler.SelectedIndex == -1)
                return;

            listeGuncelleniyor = true;
            lstDeliller.SelectedIndex = -1;
            listeGuncelleniyor = false;

            int sira = lstSupheliler.SelectedIndex;
            lblDetayBaslik.Text = "İFADE: " + supheliAdlari[sira] + " (" + supheliMeslekleri[sira] + ")";
            txtDetay.Text = supheliIfadeleri[sira];
        }

        private void btnSucla_Click(object sender, EventArgs e)
        {
            if (oyunBitti)
                return;

            if (cmbSuclu.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen önce suçlayacağınız kişiyi listeden seçin.");
                return;
            }

            string secilenKisi = cmbSuclu.SelectedItem.ToString();

            DialogResult onay = MessageBox.Show(
                secilenKisi + " adlı kişiyi suçlamak istediğine emin misin?",
                "Karar Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            sonSecilenSuclu = secilenKisi;

            if (secilenKisi == gercekSuclu)
            {
                sureTimer.Stop();
                oyunBitti = true;
                btnSucla.Enabled = false;
                cmbSuclu.Enabled = false;
                TumDelilleriAc();
                RaporButonunuGuncelle();

                if (zatenCozuldu)
                {
                    sonDurumYazisi = "İnceleme Modu - Doğru Tahmin";
                    lblDurum.ForeColor = Color.FromArgb(100, 200, 130);
                    lblDurum.Text = "ÇÖZÜLDÜ  |  Yeni Puan Yok";
                    lblDetayBaslik.Text = "DOSYA ÇÖZÜMÜ";
                    txtDetay.Text = "Doğru tahmin! Suçlu: " + gercekSuclu +
                                    "\r\nBu vakayı daha önce çözdüğün için yeni puan eklenmedi.\r\n\r\n" + cozumMetni;

                    MessageBox.Show(
                        "Doğru tahmin! Bu vakayı daha önce çözdüğün için yeni puan eklenmedi.\n\n" + cozumMetni,
                        "İnceleme Modu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                sonTabanPuan = TabanPuanBul();
                sonHizBonusu = HizBonusuHesapla(gecenSaniye);
                int hamToplam = sonTabanPuan + sonHizBonusu - toplamCeza;
                if (hamToplam < 0)
                    hamToplam = 0;

                if (kalanHak == 1)
                    sonKazanilanPuan = hamToplam / 2;
                else
                    sonKazanilanPuan = hamToplam;

                sonDurumYazisi = "Vaka Çözüldü";

                string sureYazisi = SureyiFormatla(gecenSaniye);
                lblDurum.ForeColor = Color.FromArgb(100, 200, 130);
                lblDurum.Text = "ÇÖZÜLDÜ!  |  +" + sonKazanilanPuan + " P  |  " + sureYazisi;
                lblDetayBaslik.Text = "DOSYA ÇÖZÜMÜ";

                string puanDetayi = "Taban: " + sonTabanPuan +
                                    "  |  Hız: +" + sonHizBonusu +
                                    "  |  Ek Delil: -" + toplamCeza +
                                    "  |  Süre: " + sureYazisi;
                if (kalanHak == 1)
                    puanDetayi = puanDetayi + "  (2. tahmin: yarım puan)";

                txtDetay.Text = "Tebrikler! Suçlu: " + gercekSuclu + "\r\n" +
                                puanDetayi + "\r\n\r\n" + cozumMetni;

                try
                {
                    Veritabani.SkorKaydet(aktifKullaniciId, seciliVakaNo, sonKazanilanPuan, true, kalanHak);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Skor kaydedilemedi: " + ex.Message);
                }

                MessageBox.Show(
                    "Tebrikler, doğru tahmin!\n" +
                    "Süre: " + sureYazisi + "\n" +
                    "Taban: " + sonTabanPuan + "  |  Hız Bonusu: +" + sonHizBonusu + "\n" +
                    "Ek Delil Kesintisi: -" + toplamCeza + " (" + ekDelilSayisi + " ek delil)\n" +
                    "Kazanılan Puan: " + sonKazanilanPuan + "\n\n" +
                    "İstersen 'RAPORU KAYDET' ile vaka raporunu .txt olarak kaydedebilirsin.\n\n" + cozumMetni,
                    "Vaka Çözüldü",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                kalanHak = kalanHak - 1;

                if (kalanHak > 0)
                {
                    DurumMetniniGuncelle();
                    MessageBox.Show(
                        "Yanlış kişi! " + secilenKisi + " bu suçu işlemedi.\nKalan hakkın: " + kalanHak,
                        "Yanlış Tahmin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    sureTimer.Stop();
                    oyunBitti = true;
                    btnSucla.Enabled = false;
                    cmbSuclu.Enabled = false;
                    TumDelilleriAc();
                    RaporButonunuGuncelle();

                    if (zatenCozuldu)
                    {
                        sonDurumYazisi = "İnceleme Modu - Hak Bitti";
                        lblDurum.ForeColor = Color.FromArgb(220, 100, 100);
                        lblDurum.Text = "İNCELEME BİTTİ  |  Kayıt Yok";
                        lblDetayBaslik.Text = "DOSYA ÇÖZÜMÜ";
                        txtDetay.Text = "Hakların bitti. Gerçek suçlu: " + gercekSuclu + "\r\n\r\n" + cozumMetni;

                        MessageBox.Show(
                            "Hakkın kalmadı! Gerçek suçlu: " + gercekSuclu + "\n\n" + cozumMetni,
                            "İnceleme Modu",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        return;
                    }

                    sonTabanPuan = TabanPuanBul();
                    sonHizBonusu = 0;
                    sonKazanilanPuan = 0;
                    sonDurumYazisi = "Başarısız (Hak Bitti)";

                    string sureYazisi = SureyiFormatla(gecenSaniye);
                    lblDurum.ForeColor = Color.FromArgb(220, 100, 100);
                    lblDurum.Text = "KAPATILDI  |  0 Puan  |  " + sureYazisi;
                    lblDetayBaslik.Text = "DOSYA ÇÖZÜMÜ";
                    txtDetay.Text = "Hakların bitti. Gerçek suçlu: " + gercekSuclu +
                                    "  |  Süre: " + sureYazisi + "\r\n\r\n" + cozumMetni;

                    try
                    {
                        Veritabani.SkorKaydet(aktifKullaniciId, seciliVakaNo, 0, false, 0);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Skor kaydedilemedi: " + ex.Message);
                    }

                    MessageBox.Show(
                        "Hakkın kalmadı! Gerçek suçlu: " + gercekSuclu +
                        "\nSüre: " + sureYazisi + "\n\n" + cozumMetni,
                        "Vaka Başarısız",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        
        private void btnGrafik_Click(object sender, EventArgs e)
        {
            if (hareketKayitlari.Count == 0)
            {
                MessageBox.Show("Bu vaka dosyasında saatlik hareket verisi bulunamadı.");
                return;
            }

            acikGrafikForm = new Form();
            acikGrafikForm.Text = "Saatlik Hareket Grafiği - Vaka #" + seciliVakaNo;
            acikGrafikForm.BackColor = Color.FromArgb(20, 22, 26);
            acikGrafikForm.ClientSize = new Size(820, 490);
            acikGrafikForm.FormBorderStyle = FormBorderStyle.FixedSingle;
            acikGrafikForm.MaximizeBox = false;
            acikGrafikForm.MinimizeBox = false;
            acikGrafikForm.StartPosition = FormStartPosition.CenterParent;

            Label lblGBaslik = new Label();
            lblGBaslik.AutoSize = true;
            lblGBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblGBaslik.ForeColor = Color.FromArgb(240, 240, 240);
            lblGBaslik.Location = new Point(24, 16);
            lblGBaslik.Text = "HAREKET SÜRE GRAFİĞİ  —  " + vakaBaslik;
            acikGrafikForm.Controls.Add(lblGBaslik);

            Label lblLejant = new Label();
            lblLejant.AutoSize = true;
            lblLejant.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular);
            lblLejant.ForeColor = Color.FromArgb(180, 185, 195);
            lblLejant.Location = new Point(26, 44);
            lblLejant.Text = "Olay aralığı: " + olayAciklama + "  |  Saat detayları aşağıdaki listededir.";
            acikGrafikForm.Controls.Add(lblLejant);

            Chart chartHareket = new Chart();
            chartHareket.Name = "chartHareket";
            chartHareket.BackColor = Color.FromArgb(28, 31, 38);
            chartHareket.BorderlineColor = Color.FromArgb(218, 165, 32);
            chartHareket.BorderlineDashStyle = ChartDashStyle.Solid;
            chartHareket.BorderlineWidth = 1;
            chartHareket.Location = new Point(24, 72);
            chartHareket.Size = new Size(772, 250);

            ChartArea alan = new ChartArea("HareketAlani");
            alan.BackColor = Color.FromArgb(35, 38, 45);
            alan.AxisX.LabelStyle.ForeColor = Color.FromArgb(235, 238, 245);
            alan.AxisX.LineColor = Color.FromArgb(90, 96, 110);
            alan.AxisX.MajorGrid.Enabled = false;
            alan.AxisX.Interval = 1;

            alan.AxisY.LabelStyle.ForeColor = Color.FromArgb(190, 195, 205);
            alan.AxisY.LineColor = Color.FromArgb(90, 96, 110);
            alan.AxisY.MajorGrid.LineColor = Color.FromArgb(55, 60, 70);
            alan.AxisY.Title = "Dakika";
            alan.AxisY.TitleForeColor = Color.FromArgb(190, 195, 205);
            alan.AxisY.Minimum = 0;

            chartHareket.ChartAreas.Clear();
            chartHareket.ChartAreas.Add(alan);

            Legend legend = new Legend("HareketLegend");
            legend.BackColor = Color.FromArgb(28, 31, 38);
            legend.ForeColor = Color.FromArgb(225, 228, 235);
            legend.Docking = Docking.Bottom;
            chartHareket.Legends.Clear();
            chartHareket.Legends.Add(legend);
            chartHareket.Titles.Clear();

            Series seriKayit = new Series("Doğrulanmış Kayıt (dk)");
            seriKayit.ChartArea = "HareketAlani";
            seriKayit.Legend = "HareketLegend";
            seriKayit.Color = Color.FromArgb(100, 200, 130);
            seriKayit.IsValueShownAsLabel = true;
            seriKayit.LabelForeColor = Color.FromArgb(240, 240, 240);

            Series seriBeyan = new Series("Şüpheli Beyanı (dk)");
            seriBeyan.ChartArea = "HareketAlani";
            seriBeyan.Legend = "HareketLegend";
            seriBeyan.Color = Color.FromArgb(218, 165, 32);
            seriBeyan.IsValueShownAsLabel = true;
            seriBeyan.LabelForeColor = Color.FromArgb(240, 240, 240);

            int maxSure = 0;

            for (int i = 0; i < supheliAdlari.Count; i++)
            {
                string ad = supheliAdlari[i];
                int kayitDk = 0;
                int beyanDk = 0;

                for (int j = 0; j < hareketKayitlari.Count; j++)
                {
                    HareketKaydi hk = hareketKayitlari[j];
                    if (hk.SupheliAdi != ad)
                        continue;

                    int hBas = hk.BaslangicDk;
                    if (hBas < grafikBaslangicDk)
                        hBas = grafikBaslangicDk;

                    int hBit = hk.BitisDk;
                    if (hBit > grafikBitisDk)
                        hBit = grafikBitisDk;

                    if (hBit <= hBas)
                        continue;

                    int sure = hBit - hBas;
                    if (hk.Tur == "Kayit")
                        kayitDk = kayitDk + sure;
                    else
                        beyanDk = beyanDk + sure;
                }

                if (kayitDk > maxSure)
                    maxSure = kayitDk;
                if (beyanDk > maxSure)
                    maxSure = beyanDk;

                seriKayit.Points.AddXY(ad, kayitDk);
                seriBeyan.Points.AddXY(ad, beyanDk);
            }

            if (maxSure == 0)
                alan.AxisY.Maximum = 30;
            else
                alan.AxisY.Maximum = maxSure + 10;

            chartHareket.Series.Clear();
            chartHareket.Series.Add(seriKayit);
            chartHareket.Series.Add(seriBeyan);
            acikGrafikForm.Controls.Add(chartHareket);

            TextBox txtListe = new TextBox();
            txtListe.BackColor = Color.FromArgb(28, 31, 38);
            txtListe.BorderStyle = BorderStyle.FixedSingle;
            txtListe.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            txtListe.ForeColor = Color.FromArgb(225, 228, 235);
            txtListe.Location = new Point(24, 334);
            txtListe.Multiline = true;
            txtListe.ReadOnly = true;
            txtListe.ScrollBars = ScrollBars.Vertical;
            txtListe.Size = new Size(772, 100);

            string listeMetni = "";
            for (int i = 0; i < hareketKayitlari.Count; i++)
            {
                HareketKaydi hk = hareketKayitlari[i];
                string turYazi = "Beyan";
                if (hk.Tur == "Kayit")
                    turYazi = "Kayıt";

                listeMetni = listeMetni + hk.SupheliAdi + "  |  " + hk.BaslangicSaat + " - " + hk.BitisSaat + "  |  " + hk.Konum + "  [" + turYazi + "]\r\n";
            }
            txtListe.Text = listeMetni;
            acikGrafikForm.Controls.Add(txtListe);

            Button btnGKapat = new Button();
            btnGKapat.BackColor = Color.FromArgb(218, 165, 32);
            btnGKapat.Cursor = Cursors.Hand;
            btnGKapat.FlatAppearance.BorderSize = 0;
            btnGKapat.FlatStyle = FlatStyle.Flat;
            btnGKapat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGKapat.ForeColor = Color.FromArgb(18, 20, 24);
            btnGKapat.Location = new Point(656, 444);
            btnGKapat.Size = new Size(140, 34);
            btnGKapat.Text = "KAPAT";
            btnGKapat.UseVisualStyleBackColor = false;
            btnGKapat.Click += btnGrafikKapat_Click;
            acikGrafikForm.Controls.Add(btnGKapat);

            acikGrafikForm.ShowDialog(this);
            acikGrafikForm.Dispose();
            acikGrafikForm = null;
        }

        private void btnGrafikKapat_Click(object sender, EventArgs e)
        {
            if (acikGrafikForm != null)
                acikGrafikForm.Close();
        }

        
        private void btnRaporKaydet_Click(object sender, EventArgs e)
        {
            if (!oyunBitti && !zatenCozuldu)
            {
                MessageBox.Show("Vaka raporunu kaydetmek için önce vakayı tamamlamalısın.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "Vaka Raporunu Kaydet";
            sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
            sfd.FileName = "SogukDosya_Vaka" + seciliVakaNo + "_Rapor.txt";

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            string r = "";
            r = r + "==========================================\r\n";
            r = r + "          SOĞUK DOSYA - VAKA RAPORU\r\n";
            r = r + "==========================================\r\n";
            r = r + "Tarih           : " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "\r\n";
            r = r + "Dedektif        : " + aktifKullaniciAdi + "\r\n";
            r = r + "Vaka            : #" + seciliVakaNo + " - " + vakaBaslik + "\r\n";
            r = r + "Zorluk          : " + vakaZorluk + "\r\n";

            if (zatenCozuldu && sonDurumYazisi == "")
            {
                r = r + "Sonuç           : Daha Önce Çözüldü (İnceleme Modu)\r\n";
                r = r + "Kayıtlı Puan    : " + kayitliEnYuksekPuan + "\r\n";
            }
            else
            {
                int yazilacakPuan = sonKazanilanPuan;
                if (zatenCozuldu)
                    yazilacakPuan = 0;

                r = r + "Sonuç           : " + sonDurumYazisi + "\r\n";
                r = r + "Seçilen Şüpheli : " + sonSecilenSuclu + "\r\n";
                r = r + "Geçen Süre      : " + SureyiFormatla(gecenSaniye) + "\r\n";
                r = r + "Taban Puan      : " + sonTabanPuan + "\r\n";
                r = r + "Hız Bonusu      : +" + sonHizBonusu + "\r\n";
                r = r + "Ek Delil Cezası : -" + toplamCeza + " (" + ekDelilSayisi + " ek delil)\r\n";
                r = r + "Kazanılan Puan  : " + yazilacakPuan + "\r\n";
            }

            r = r + "Gerçek Suçlu    : " + gercekSuclu + "\r\n\r\n";
            r = r + "--- OLAY ÖZETİ ---\r\n";
            r = r + vakaOzet + "\r\n\r\n";
            r = r + "--- ÇÖZÜM ---\r\n";
            r = r + cozumMetni + "\r\n\r\n";
            r = r + "--- DELİLLER (" + delilBasliklari.Count + ") ---\r\n";
            for (int i = 0; i < delilBasliklari.Count; i++)
                r = r + (i + 1) + ". " + delilBasliklari[i] + ": " + delilDetaylari[i] + "\r\n";

            r = r + "\r\n--- ŞÜPHELİ İFADELERİ ---\r\n";
            for (int i = 0; i < supheliAdlari.Count; i++)
                r = r + "- " + supheliAdlari[i] + " (" + supheliMeslekleri[i] + "): " + supheliIfadeleri[i] + "\r\n";

            r = r + "\r\n--- SAATLİK HAREKET KAYITLARI ---\r\n";
            if (olayAciklama != "")
                r = r + "Olay Aralığı: " + olayAciklama + "\r\n";

            for (int i = 0; i < hareketKayitlari.Count; i++)
            {
                HareketKaydi hk = hareketKayitlari[i];
                string turYazi = "Beyan";
                if (hk.Tur == "Kayit")
                    turYazi = "Kayıt";
                r = r + "- " + hk.SupheliAdi + " | " + hk.BaslangicSaat + "-" + hk.BitisSaat + " | " + hk.Konum + " [" + turYazi + "]\r\n";
            }

            try
            {
                File.WriteAllText(sfd.FileName, r, Encoding.UTF8);
                MessageBox.Show("Vaka raporu kaydedildi:\n" + sfd.FileName, "Rapor Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            sureTimer.Stop();
            FrmVakaArsivi arsiv = new FrmVakaArsivi(aktifKullaniciId, aktifKullaniciAdi);
            arsiv.Show();
            this.Close();
        }
    }
}