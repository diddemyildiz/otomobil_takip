using System;
using System.Collections.Generic;
using System.Globalization;
using MySql.Data.MySqlClient;
using otomobil_takip.Models;

namespace otomobil_takip.Repositories
{
    public class AracRepository
    {
        public List<Arac> TumunuGetir()
        {
            List<Arac> liste = new List<Arac>();
            string sql = @"SELECT a.Id, a.MusteriId, a.Plaka, a.Marka, a.Model, a.Yil, a.Kilometre,
                                  m.AdSoyad AS MusteriAdi
                           FROM araclar a
                           INNER JOIN musteriler m ON a.MusteriId = m.Id
                           ORDER BY a.Plaka ASC";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        liste.Add(SatirdanArac(reader));
                    }
                }
            }
            return liste;
        }

        public List<Arac> MusteriyeGoreGetir(int musteriId)
        {
            List<Arac> liste = new List<Arac>();
            string sql = @"SELECT a.Id, a.MusteriId, a.Plaka, a.Marka, a.Model, a.Yil, a.Kilometre,
                                  m.AdSoyad AS MusteriAdi
                           FROM araclar a
                           INNER JOIN musteriler m ON a.MusteriId = m.Id
                           WHERE a.MusteriId = @musteriId
                           ORDER BY a.Plaka ASC";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@musteriId", musteriId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(SatirdanArac(reader));
                        }
                    }
                }
            }
            return liste;
        }

        public List<Arac> Ara(string aramaMetni)
        {
            List<Arac> liste = new List<Arac>();
            string sql = @"SELECT a.Id, a.MusteriId, a.Plaka, a.Marka, a.Model, a.Yil, a.Kilometre,
                                  m.AdSoyad AS MusteriAdi
                           FROM araclar a
                           INNER JOIN musteriler m ON a.MusteriId = m.Id
                           WHERE a.Plaka LIKE @arama
                              OR a.Marka LIKE @arama
                              OR a.Model LIKE @arama
                              OR m.AdSoyad LIKE @arama
                           ORDER BY a.Plaka ASC";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@arama", "%" + (aramaMetni ?? string.Empty).Trim() + "%");
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(SatirdanArac(reader));
                        }
                    }
                }
            }
            return liste;
        }

        public Arac IdIleGetir(int id)
        {
            string sql = @"SELECT a.Id, a.MusteriId, a.Plaka, a.Marka, a.Model, a.Yil, a.Kilometre,
                                  m.AdSoyad AS MusteriAdi
                           FROM araclar a
                           INNER JOIN musteriler m ON a.MusteriId = m.Id
                           WHERE a.Id = @id";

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
                            return SatirdanArac(reader);
                        }
                    }
                }
            }
            return null;
        }

        public bool PlakaVarMi(string plaka, int haricId = 0)
        {
            string temizPlaka = (plaka ?? string.Empty).Trim().ToUpper(CultureInfo.InvariantCulture);
            string sql = "SELECT COUNT(*) FROM araclar WHERE Plaka = @plaka AND Id <> @haricId";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@plaka", temizPlaka);
                    cmd.Parameters.AddWithValue("@haricId", haricId);
                    int adet = Convert.ToInt32(cmd.ExecuteScalar());
                    return adet > 0;
                }
            }
        }

        public int Ekle(Arac arac)
        {
            string sql = @"INSERT INTO araclar (MusteriId, Plaka, Marka, Model, Yil, Kilometre)
                           VALUES (@musteriId, @plaka, @marka, @model, @yil, @kilometre);
                           SELECT LAST_INSERT_ID();";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@musteriId", arac.MusteriId);
                    cmd.Parameters.AddWithValue("@plaka", (arac.Plaka ?? string.Empty).Trim().ToUpper(CultureInfo.InvariantCulture));
                    cmd.Parameters.AddWithValue("@marka", arac.Marka.Trim());
                    cmd.Parameters.AddWithValue("@model", arac.Model.Trim());
                    cmd.Parameters.AddWithValue("@yil", arac.Yil > 0 ? (object)arac.Yil : DBNull.Value);
                    cmd.Parameters.AddWithValue("@kilometre", arac.Kilometre);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool Guncelle(Arac arac)
        {
            string sql = @"UPDATE araclar
                           SET MusteriId = @musteriId,
                               Plaka = @plaka,
                               Marka = @marka,
                               Model = @model,
                               Yil = @yil,
                               Kilometre = @kilometre
                           WHERE Id = @id";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@musteriId", arac.MusteriId);
                    cmd.Parameters.AddWithValue("@plaka", (arac.Plaka ?? string.Empty).Trim().ToUpper(CultureInfo.InvariantCulture));
                    cmd.Parameters.AddWithValue("@marka", arac.Marka.Trim());
                    cmd.Parameters.AddWithValue("@model", arac.Model.Trim());
                    cmd.Parameters.AddWithValue("@yil", arac.Yil > 0 ? (object)arac.Yil : DBNull.Value);
                    cmd.Parameters.AddWithValue("@kilometre", arac.Kilometre);
                    cmd.Parameters.AddWithValue("@id", arac.Id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Sil(int id)
        {
            string sql = "DELETE FROM araclar WHERE Id = @id";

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

        private Arac SatirdanArac(MySqlDataReader reader)
        {
            return new Arac
            {
                Id = reader.GetInt32("Id"),
                MusteriId = reader.GetInt32("MusteriId"),
                Plaka = reader.GetString("Plaka"),
                Marka = reader.GetString("Marka"),
                Model = reader.GetString("Model"),
                Yil = reader.IsDBNull(reader.GetOrdinal("Yil")) ? 0 : reader.GetInt32("Yil"),
                Kilometre = reader.IsDBNull(reader.GetOrdinal("Kilometre")) ? 0 : reader.GetInt32("Kilometre"),
                MusteriAdi = reader.IsDBNull(reader.GetOrdinal("MusteriAdi")) ? string.Empty : reader.GetString("MusteriAdi")
            };
        }
    }
}