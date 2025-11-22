using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace firehesap
{
    public class DatabaseHelper
    {
        private static string dbDosyasi = "KumasHesap.sqlite";
        private static string connectionString = $"Data Source={dbDosyasi};Version=3;";

        /// <summary>
        /// Veritabanı dosyası ve Hesaplamalar tablosu yoksa oluşturur.
        /// </summary>
        public static void VeritabaniOlustur()
        {
            if (!File.Exists(dbDosyasi))
            {
                SQLiteConnection.CreateFile(dbDosyasi);
                using (var baglanti = new SQLiteConnection(connectionString))
                {
                    baglanti.Open();
                    string sql = @"
                    CREATE TABLE Hesaplamalar (
                        ID INTEGER PRIMARY KEY AUTOINCREMENT,
                        UrunTipi TEXT NOT NULL, 
                        Genislik REAL NOT NULL,
                        Kenar REAL NOT NULL,
                        Uzunluk REAL NOT NULL,
                        Kusur REAL NOT NULL,
                        MarkerVerimi REAL NOT NULL,
                        Fire REAL NOT NULL,
                        NetAdet INTEGER NOT NULL,
                        Tarih TEXT NOT NULL
                    )";
                    SQLiteCommand komut = new SQLiteCommand(sql, baglanti);
                    komut.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Verilen girdi parametreleriyle bir kaydın veritabanında mevcut olup olmadığını kontrol eder.
        /// </summary>
        public static bool KayitMevcutMu(string urunTipi, double genislik, double kenar, double uzunluk, double kusur, double marker)
        {
            using (var baglanti = new SQLiteConnection(connectionString))
            {
                baglanti.Open();
                string sql = "SELECT COUNT(*) FROM Hesaplamalar WHERE UrunTipi = @p0 AND Genislik = @p1 AND Kenar = @p2 AND Uzunluk = @p3 AND Kusur = @p4 AND MarkerVerimi = @p5";
                SQLiteCommand komut = new SQLiteCommand(sql, baglanti);
                komut.Parameters.AddWithValue("@p0", urunTipi);
                komut.Parameters.AddWithValue("@p1", genislik);
                komut.Parameters.AddWithValue("@p2", kenar);
                komut.Parameters.AddWithValue("@p3", uzunluk);
                komut.Parameters.AddWithValue("@p4", kusur);
                komut.Parameters.AddWithValue("@p5", marker);
                long count = (long)komut.ExecuteScalar();
                return count > 0;
            }
        }

        /// <summary>
        /// Yeni bir hesaplama kaydını veritabanına ekler.
        /// </summary>
        public static void KayitEkle(string urunTipi, double genislik, double kenar, double uzunluk, double kusur, double marker, double fire, int netAdet)
        {
            using (var baglanti = new SQLiteConnection(connectionString))
            {
                baglanti.Open();
                string sql = "INSERT INTO Hesaplamalar (UrunTipi, Genislik, Kenar, Uzunluk, Kusur, MarkerVerimi, Fire, NetAdet, Tarih) VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8)";
                SQLiteCommand komut = new SQLiteCommand(sql, baglanti);
                komut.Parameters.AddWithValue("@p0", urunTipi);
                komut.Parameters.AddWithValue("@p1", genislik);
                komut.Parameters.AddWithValue("@p2", kenar);
                komut.Parameters.AddWithValue("@p3", uzunluk);
                komut.Parameters.AddWithValue("@p4", kusur);
                komut.Parameters.AddWithValue("@p5", marker);
                komut.Parameters.AddWithValue("@p6", fire);
                komut.Parameters.AddWithValue("@p7", netAdet);
                komut.Parameters.AddWithValue("@p8", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                komut.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Veritabanındaki tüm kayıtları bir DataTable olarak döndürür.
        /// </summary>
        public static DataTable TumKayitlariGetir()
        {
            using (var baglanti = new SQLiteConnection(connectionString))
            {
                baglanti.Open();
                string sql = "SELECT * FROM Hesaplamalar ORDER BY ID DESC";
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, baglanti);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}