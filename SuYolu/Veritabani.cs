using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace SuYolu
{
    public static class Veritabani
    {
        private static string baglantiYolu = "Data Source=" + Path.Combine(Application.StartupPath, "suyolu.db");

        private static SqliteConnection BaglantiAc()
        {
            SqliteConnection baglanti = new SqliteConnection(baglantiYolu);
            baglanti.Open();
            return baglanti;
        }

        public static void TablolariOlustur()
        {
            using (SqliteConnection baglanti = BaglantiAc())
            {
                SqliteCommand komut = baglanti.CreateCommand();
                komut.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT NOT NULL UNIQUE,
                        Sifre TEXT NOT NULL,
                        Tuz TEXT NOT NULL
                    );
                    CREATE TABLE IF NOT EXISTS Skorlar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciId INTEGER NOT NULL,
                        Seviye INTEGER NOT NULL,
                        Puan INTEGER NOT NULL,
                        Hamle INTEGER NOT NULL,
                        Tarih TEXT NOT NULL,
                        FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id)
                    );";
                komut.ExecuteNonQuery();
            }
        }

        // Şifre veritabanında açık halde durmasın diye tuz ile birlikte özeti alınır
        private static string SifreOzeti(string sifre, string tuz)
        {
            byte[] ozet = SHA256.HashData(Encoding.UTF8.GetBytes(tuz + sifre));
            return Convert.ToHexString(ozet);
        }

        // Kullanıcı adı daha önce alınmışsa false döner
        public static bool KullaniciEkle(string ad, string sifre)
        {
            using (SqliteConnection baglanti = BaglantiAc())
            {
                SqliteCommand kontrol = baglanti.CreateCommand();
                kontrol.CommandText = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @ad";
                kontrol.Parameters.AddWithValue("@ad", ad);
                if (Convert.ToInt32(kontrol.ExecuteScalar()) > 0)
                    return false;

                string tuz = Guid.NewGuid().ToString();

                SqliteCommand ekle = baglanti.CreateCommand();
                ekle.CommandText = "INSERT INTO Kullanicilar (KullaniciAdi, Sifre, Tuz) VALUES (@ad, @sifre, @tuz)";
                ekle.Parameters.AddWithValue("@ad", ad);
                ekle.Parameters.AddWithValue("@sifre", SifreOzeti(sifre, tuz));
                ekle.Parameters.AddWithValue("@tuz", tuz);
                ekle.ExecuteNonQuery();
                return true;
            }
        }

        // Bilgiler yanlışsa null döner
        public static Kullanici GirisYap(string ad, string sifre)
        {
            using (SqliteConnection baglanti = BaglantiAc())
            {
                SqliteCommand komut = baglanti.CreateCommand();
                komut.CommandText = "SELECT Id, KullaniciAdi, Sifre, Tuz FROM Kullanicilar WHERE KullaniciAdi = @ad";
                komut.Parameters.AddWithValue("@ad", ad);

                using (SqliteDataReader dr = komut.ExecuteReader())
                {
                    if (!dr.Read())
                        return null;

                    if (dr.GetString(2) != SifreOzeti(sifre, dr.GetString(3)))
                        return null;

                    Kullanici k = new Kullanici();
                    k.Id = dr.GetInt32(0);
                    k.Ad = dr.GetString(1);
                    return k;
                }
            }
        }

        public static void SkorEkle(int kullaniciId, int seviye, int puan, int hamle)
        {
            using (SqliteConnection baglanti = BaglantiAc())
            {
                SqliteCommand komut = baglanti.CreateCommand();
                komut.CommandText = "INSERT INTO Skorlar (KullaniciId, Seviye, Puan, Hamle, Tarih) VALUES (@k, @s, @p, @h, @t)";
                komut.Parameters.AddWithValue("@k", kullaniciId);
                komut.Parameters.AddWithValue("@s", seviye);
                komut.Parameters.AddWithValue("@p", puan);
                komut.Parameters.AddWithValue("@h", hamle);
                komut.Parameters.AddWithValue("@t", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                komut.ExecuteNonQuery();
            }
        }

        // Oyuncunun bitirdiği en yüksek seviye, hiç bitirmediyse 0
        public static int SonBitenSeviye(int kullaniciId)
        {
            return SayiGetir("SELECT IFNULL(MAX(Seviye), 0) FROM Skorlar WHERE KullaniciId = @k", kullaniciId);
        }

        public static int ToplamPuan(int kullaniciId)
        {
            return SayiGetir("SELECT IFNULL(SUM(Puan), 0) FROM Skorlar WHERE KullaniciId = @k", kullaniciId);
        }

        private static int SayiGetir(string sorgu, int kullaniciId)
        {
            using (SqliteConnection baglanti = BaglantiAc())
            {
                SqliteCommand komut = baglanti.CreateCommand();
                komut.CommandText = sorgu;
                komut.Parameters.AddWithValue("@k", kullaniciId);
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        public static List<Skor> EnIyiSkorlar()
        {
            return SkorListele(@"SELECT k.KullaniciAdi, s.Seviye, s.Puan, s.Hamle, s.Tarih
                                 FROM Skorlar s INNER JOIN Kullanicilar k ON k.Id = s.KullaniciId
                                 ORDER BY s.Puan DESC LIMIT 10", 0);
        }

        public static List<Skor> OyuncununSkorlari(int kullaniciId)
        {
            return SkorListele(@"SELECT k.KullaniciAdi, s.Seviye, s.Puan, s.Hamle, s.Tarih
                                 FROM Skorlar s INNER JOIN Kullanicilar k ON k.Id = s.KullaniciId
                                 WHERE s.KullaniciId = @k ORDER BY s.Id", kullaniciId);
        }

        private static List<Skor> SkorListele(string sorgu, int kullaniciId)
        {
            List<Skor> liste = new List<Skor>();
            using (SqliteConnection baglanti = BaglantiAc())
            {
                SqliteCommand komut = baglanti.CreateCommand();
                komut.CommandText = sorgu;
                komut.Parameters.AddWithValue("@k", kullaniciId);
                using (SqliteDataReader dr = komut.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Skor s = new Skor();
                        s.Oyuncu = dr.GetString(0);
                        s.Seviye = dr.GetInt32(1);
                        s.Puan = dr.GetInt32(2);
                        s.Hamle = dr.GetInt32(3);
                        s.Tarih = dr.GetString(4);
                        liste.Add(s);
                    }
                }
            }
            return liste;
        }
    }
}
