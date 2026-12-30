using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using otomobil_takip.Models;

namespace otomobil_takip.Repositories
{
    public class KullaniciRepository
    {
        public List<Kullanici> TumunuGetir()
        {
            List<Kullanici> liste = new List<Kullanici>();
            string sql = @"SELECT Id, AdSoyad, KullaniciAdi, Rol, GuvenlikSorusu, Aktif, OlusturmaTarihi
                           FROM kullanicilar
                           ORDER BY Rol ASC, AdSoyad ASC";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        liste.Add(SatirdanKullanici(reader, false));
                    }
                }
            }
            return liste;
        }

        public Kullanici KullaniciAdiIleGetir(string kullaniciAdi)
        {
            string sql = @"SELECT Id, AdSoyad, KullaniciAdi, SifreHash, Rol, GuvenlikSorusu, GuvenlikCevapHash, Aktif, OlusturmaTarihi
                           FROM kullanicilar
                           WHERE LOWER(KullaniciAdi) = LOWER(@kullaniciAdi)
                           LIMIT 1";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kullaniciAdi", (kullaniciAdi ?? string.Empty).Trim());
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return SatirdanKullanici(reader, true);
                        }
                    }
                }
            }
            return null;
        }

        public Kullanici IdIleGetir(int id)
        {
            string sql = @"SELECT Id, AdSoyad, KullaniciAdi, SifreHash, Rol, GuvenlikSorusu, GuvenlikCevapHash, Aktif, OlusturmaTarihi
                           FROM kullanicilar
                           WHERE Id = @id
                           LIMIT 1";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return SatirdanKullanici(reader, true);
                        }
                    }
                }
            }
            return null;
        }

        public int KullaniciSayisi()
        {
            string sql = "SELECT COUNT(*) FROM kullanicilar";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int AktifPatronSayisi()
        {
            string sql = "SELECT COUNT(*) FROM kullanicilar WHERE Rol = 'Patron' AND Aktif = 1";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool KullaniciAdiVarMi(string kullaniciAdi, int haricId = 0)
        {
            string sql = "SELECT COUNT(*) FROM kullanicilar WHERE LOWER(KullaniciAdi) = LOWER(@kullaniciAdi) AND Id <> @haricId";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kullaniciAdi", (kullaniciAdi ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@haricId", haricId);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public int Ekle(Kullanici kullanici)
        {
            string sql = @"INSERT INTO kullanicilar (AdSoyad, KullaniciAdi, SifreHash, Rol, GuvenlikSorusu, GuvenlikCevapHash, Aktif)
                           VALUES (@adSoyad, @kullaniciAdi, @sifreHash, @rol, @soru, @cevapHash, @aktif);
                           SELECT LAST_INSERT_ID();";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@adSoyad", kullanici.AdSoyad.Trim());
                    cmd.Parameters.AddWithValue("@kullaniciAdi", kullanici.KullaniciAdi.Trim());
                    cmd.Parameters.AddWithValue("@sifreHash", kullanici.SifreHash);
                    cmd.Parameters.AddWithValue("@rol", kullanici.Rol);
                    cmd.Parameters.AddWithValue("@soru", kullanici.GuvenlikSorusu.Trim());
                    cmd.Parameters.AddWithValue("@cevapHash", kullanici.GuvenlikCevapHash);
                    cmd.Parameters.AddWithValue("@aktif", kullanici.Aktif ? 1 : 0);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool BilgiGuncelle(int id, string adSoyad, string kullaniciAdi, string rol, string guvenlikSorusu, string yeniCevapHash, bool aktif)
        {
            bool cevapDegisecek = !string.IsNullOrWhiteSpace(yeniCevapHash);
            string sql = cevapDegisecek
                ? @"UPDATE kullanicilar
                    SET AdSoyad = @adSoyad, KullaniciAdi = @kullaniciAdi, Rol = @rol,
                        GuvenlikSorusu = @soru, GuvenlikCevapHash = @cevapHash, Aktif = @aktif
                    WHERE Id = @id"
                : @"UPDATE kullanicilar
                    SET AdSoyad = @adSoyad, KullaniciAdi = @kullaniciAdi, Rol = @rol,
                        GuvenlikSorusu = @soru, Aktif = @aktif
                    WHERE Id = @id";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@adSoyad", adSoyad.Trim());
                    cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi.Trim());
                    cmd.Parameters.AddWithValue("@rol", rol);
                    cmd.Parameters.AddWithValue("@soru", guvenlikSorusu.Trim());
                    if (cevapDegisecek)
                    {
                        cmd.Parameters.AddWithValue("@cevapHash", yeniCevapHash);
                    }
                    cmd.Parameters.AddWithValue("@aktif", aktif ? 1 : 0);
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool SifreGuncelle(int id, string yeniSifreHash)
        {
            string sql = "UPDATE kullanicilar SET SifreHash = @sifreHash WHERE Id = @id";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sifreHash", yeniSifreHash);
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Sil(int id)
        {
            string sql = "DELETE FROM kullanicilar WHERE Id = @id";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private Kullanici SatirdanKullanici(MySqlDataReader reader, bool hashlerDahil)
        {
            return new Kullanici
            {
                Id = reader.GetInt32("Id"),
                AdSoyad = reader.GetString("AdSoyad"),
                KullaniciAdi = reader.GetString("KullaniciAdi"),
                SifreHash = hashlerDahil && !reader.IsDBNull(reader.GetOrdinal("SifreHash"))
                    ? reader.GetString("SifreHash")
                    : string.Empty,
                Rol = reader.GetString("Rol"),
                GuvenlikSorusu = reader.IsDBNull(reader.GetOrdinal("GuvenlikSorusu"))
                    ? string.Empty
                    : reader.GetString("GuvenlikSorusu"),
                GuvenlikCevapHash = hashlerDahil && !reader.IsDBNull(reader.GetOrdinal("GuvenlikCevapHash"))
                    ? reader.GetString("GuvenlikCevapHash")
                    : string.Empty,
                Aktif = Convert.ToInt32(reader["Aktif"]) == 1,
                OlusturmaTarihi = reader.IsDBNull(reader.GetOrdinal("OlusturmaTarihi"))
                    ? DateTime.Now
                    : reader.GetDateTime("OlusturmaTarihi")
            };
        }
    }
}