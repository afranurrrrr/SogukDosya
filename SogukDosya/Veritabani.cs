using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace SogukDosya
{
    internal class Veritabani
    {
        static string baglantiYolu = "Data Source=" + Application.StartupPath + "\\sogukdosya.db;Version=3;Foreign Keys=True;";

        // Program ilk acildiginda tablolar yoksa olusturur
        public static void VeritabaniHazirla()
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiYolu))
            {
                baglanti.Open();

                string kullaniciTablo = "CREATE TABLE IF NOT EXISTS Kullanicilar (" +
                                        "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                                        "KullaniciAdi TEXT NOT NULL UNIQUE, " +
                                        "Sifre TEXT NOT NULL, " +
                                        "KayitTarihi TEXT NOT NULL)";

                SQLiteCommand komut1 = new SQLiteCommand(kullaniciTablo, baglanti);
                komut1.ExecuteNonQuery();

                string skorTablo = "CREATE TABLE IF NOT EXISTS OyunSkorlari (" +
                                   "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                                   "KullaniciId INTEGER NOT NULL, " +
                                   "VakaNo INTEGER NOT NULL, " +
                                   "Puan INTEGER NOT NULL, " +
                                   "BasariliMi INTEGER NOT NULL, " +
                                   "KalanHak INTEGER NOT NULL, " +
                                   "Tarih TEXT NOT NULL, " +
                                   "FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id))";

                SQLiteCommand komut2 = new SQLiteCommand(skorTablo, baglanti);
                komut2.ExecuteNonQuery();
            }
        }

        // Ayni kullanici adi daha once alinmis mi kontrol eder
        public static bool KullaniciVarMi(string kullaniciAdi)
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiYolu))
            {
                baglanti.Open();

                string sorgu = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @ad";
                SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@ad", kullaniciAdi);

                int sayi = Convert.ToInt32(komut.ExecuteScalar());
                return sayi > 0;
            }
        }

        // Yeni kullanici kaydi ekler
        public static void KullaniciKaydet(string kullaniciAdi, string sifre)
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiYolu))
            {
                baglanti.Open();

                string sorgu = "INSERT INTO Kullanicilar (KullaniciAdi, Sifre, KayitTarihi) VALUES (@ad, @sifre, @tarih)";
                SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@ad", kullaniciAdi);
                komut.Parameters.AddWithValue("@sifre", sifre);
                komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                komut.ExecuteNonQuery();
            }
        }

        // Giris dogruysa kullanici Id dondurur, yanlissa -1 dondurur
        public static int GirisKontrol(string kullaniciAdi, string sifre)
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiYolu))
            {
                baglanti.Open();

                string sorgu = "SELECT Id FROM Kullanicilar WHERE KullaniciAdi = @ad AND Sifre = @sifre";
                SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@ad", kullaniciAdi);
                komut.Parameters.AddWithValue("@sifre", sifre);

                object sonuc = komut.ExecuteScalar();

                if (sonuc != null)
                {
                    return Convert.ToInt32(sonuc);
                }
                else
                {
                    return -1;
                }
            }
        }

        // Oyun bitince puani kaydeder
        public static void SkorKaydet(int kullaniciId, int vakaNo, int puan, bool basariliMi, int kalanHak)
        {
            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiYolu))
            {
                baglanti.Open();

                string sorgu = "INSERT INTO OyunSkorlari (KullaniciId, VakaNo, Puan, BasariliMi, KalanHak, Tarih) " +
                               "VALUES (@kId, @vaka, @puan, @basari, @hak, @tarih)";
                SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@kId", kullaniciId);
                komut.Parameters.AddWithValue("@vaka", vakaNo);
                komut.Parameters.AddWithValue("@puan", puan);

                if (basariliMi)
                    komut.Parameters.AddWithValue("@basari", 1);
                else
                    komut.Parameters.AddWithValue("@basari", 0);

                komut.Parameters.AddWithValue("@hak", kalanHak);
                komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                komut.ExecuteNonQuery();
            }
        }

        // Giris yapan kisinin eski skorlarini tablo olarak getirir
        public static DataTable KullaniciSkorlariniGetir(int kullaniciId)
        {
            DataTable dt = new DataTable();

            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiYolu))
            {
                baglanti.Open();

                string sorgu = "SELECT VakaNo, Puan, BasariliMi, KalanHak, Tarih FROM OyunSkorlari " +
                               "WHERE KullaniciId = @kId ORDER BY Id DESC";
                SQLiteCommand komut = new SQLiteCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@kId", kullaniciId);

                SQLiteDataAdapter adaptor = new SQLiteDataAdapter(komut);
                adaptor.Fill(dt);
            }

            return dt;
        }

        // Liderlik tablosu ve grafik icin toplam puanlari getirir
        public static DataTable LiderlikTablosuGetir()
        {
            DataTable dt = new DataTable();

            using (SQLiteConnection baglanti = new SQLiteConnection(baglantiYolu))
            {
                baglanti.Open();

                string sorgu = "SELECT k.KullaniciAdi, SUM(s.Puan) AS ToplamPuan, " +
                               "SUM(s.BasariliMi) AS CozulenVaka, COUNT(s.Id) AS ToplamOyun " +
                               "FROM Kullanicilar k " +
                               "INNER JOIN OyunSkorlari s ON k.Id = s.KullaniciId " +
                               "GROUP BY k.Id, k.KullaniciAdi " +
                               "ORDER BY ToplamPuan DESC";

                SQLiteDataAdapter adaptor = new SQLiteDataAdapter(sorgu, baglanti);
                adaptor.Fill(dt);
            }

            return dt;
        }
    }
}