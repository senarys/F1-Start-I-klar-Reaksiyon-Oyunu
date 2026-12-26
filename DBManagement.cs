using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;


namespace F1Start
{
    public class DBManagement
    {
        private string dbFileName { get; set; }
        public string connectionString { get;}


        public DBManagement(string dbFileName)
        {
            this.dbFileName = dbFileName;
            connectionString = $"Data Source={dbFileName}";
            createDatabase();
        }


        public void createDatabase()
        {
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                con.Open();
                
                using(SQLiteCommand cmd = new SQLiteCommand(con))
                {
                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS Kullanicilar(id INTEGER PRIMARY KEY, kullaniciAdi TEXT NOT NULL UNIQUE, sifre TEXT NOT NULL, kayitTarihi TEXT)";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS Oyunlar(id INTEGER PRIMARY KEY, kullaniciId INTEGER NOT NULL, SEVIYE INTEGER NOT NULL, PUAN INTEGER NOT NULL, TARIH TEXT)";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "CREATE TABLE IF NOT EXISTS Denemeler(id INTEGER PRIMARY KEY, oyunId INTEGER NOT NULL, kullaniciId INTEGER NOT NULL, denemeNo INTEGER NOT NULL, tepkiMs INTEGER, sonuc TEXT NOT NULL)";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool KullaniciEkle(string kullaniciAdi, string sifre)
        {
            try
            {
                using (SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    string commandText = "INSERT INTO kullanicilar(kullaniciAdi, sifre, kayitTarihi)VALUES(@kullaniciAdi,@sifre,@kayitTarihi)";
                    using (SQLiteCommand cmd = new SQLiteCommand(commandText, con))
                    {
                        cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                        cmd.Parameters.AddWithValue("@sifre", sifre);
                        cmd.Parameters.AddWithValue("@kayitTarihi", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmd.ExecuteNonQuery();

                        return true;
                    }
                }
            }
            catch (SQLiteException exc)
            {
                if (exc.ResultCode == SQLiteErrorCode.Constraint)
                {
                    return false;
                }
                throw;
            }
        }

        public int GirisKontrol(string kullaniciAdi, string sifre)
        {
           
                using(SQLiteConnection con = new SQLiteConnection(connectionString))
                {
                    con.Open();
                    using (SQLiteCommand cmd = new SQLiteCommand(con))
                    {
                        cmd.CommandText = "SELECT id FROM kullanicilar WHERE kullaniciAdi = @kullaniciAdi AND sifre = @sifre";
                        cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);
                        cmd.Parameters.AddWithValue("@sifre", sifre);
                        cmd.ExecuteNonQuery();

                        object sonuc = cmd.ExecuteScalar();
                        if (sonuc == null)
                        {
                           return -1;
                        }
                        return Convert.ToInt32(sonuc);

                    }
                }
        }

        public void OyunKaydet(int kullaniciId, int seviye, int puan, List<Deneme> denemeler)
        {
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                con.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(con))
                {
                    cmd.CommandText = "INSERT INTO oyunlar(kullaniciId,seviye,puan,tarih) VALUES(@kullaniciId, @seviye,@puan,@tarih)";
                    cmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);
                    cmd.Parameters.AddWithValue("@seviye", seviye);
                    cmd.Parameters.AddWithValue("@puan", puan);
                    cmd.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    cmd.ExecuteNonQuery();

                    cmd.Parameters.Clear();
                    cmd.CommandText = "SELECT last_insert_rowid()";
                    long oyunId = (long)cmd.ExecuteScalar();

                    foreach(Deneme d in denemeler)
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText = "INSERT INTO Denemeler(oyunId, kullaniciId, denemeNo, tepkiMs, sonuc) VALUES(@oyunId, @kullaniciId, @denemeNo, @tepkiMs, @sonuc)";
                        cmd.Parameters.AddWithValue("@oyunId", oyunId);
                        cmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);
                        cmd.Parameters.AddWithValue("@denemeNo", d.DenemeNo);
                        cmd.Parameters.AddWithValue("@tepkiMs", (object)d.TepkiMs ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@sonuc", d.Sonuc);
                        cmd.ExecuteNonQuery();
                    }

                }
            }
        }

        public List<Deneme> DenemeleriGetir(int kullaniciId)
        {
            List<Deneme> liste = new List<Deneme>();

            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                con.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(con))
                {
                    cmd.CommandText= "SELECT denemeNo, tepkiMs, sonuc FROM Denemeler WHERE kullaniciId = @kullaniciId AND sonuc = 'gecerli' ORDER BY id";
                    cmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                       while(reader.Read())
                        {
                            liste.Add(new Deneme
                            {
                                DenemeNo = Convert.ToInt32(reader["denemeNo"]),
                                TepkiMs = Convert.ToInt32(reader["TepkiMs"]),
                                Sonuc = reader["sonuc"].ToString()

                            });
                        }

                    }
                }

            }
            return liste;
        }

        public DataTable EnIyiSkorlar(int seviye)
        {
            DataTable tablo = new DataTable();

            using(SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                con.Open();
                using(SQLiteCommand cmd = new SQLiteCommand(con))
                {
                    cmd.CommandText = "SELECT k.kullaniciAdi AS Oyuncu, o.puan AS Puan, o.tarih AS Tarih " +
                              "FROM Oyunlar o JOIN Kullanicilar k ON o.kullaniciId = k.id " +
                              "WHERE o.seviye = @seviye ORDER BY o.puan DESC LIMIT 10";
                    cmd.Parameters.AddWithValue("@seviye", seviye);

                    using(SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        tablo.Load(reader);
                    }
                }
            }


            return tablo;
        }

        public DataTable OyunlariGetir(int kullaniciId)
        {
            DataTable tablo = new DataTable();
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                con.Open();
                using (SQLiteCommand cmd = new SQLiteCommand(con))
                {
                    cmd.CommandText = "SELECT tarih AS Tarih, seviye AS Seviye, puan AS Puan FROM Oyunlar WHERE kullaniciId = @kullaniciId ORDER BY id";
                    cmd.Parameters.AddWithValue("@kullaniciId", kullaniciId);
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        tablo.Load(reader);
                    }
                }
            }
            return tablo;
        }

    }
}
