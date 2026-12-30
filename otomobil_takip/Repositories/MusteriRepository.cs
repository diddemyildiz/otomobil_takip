using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using otomobil_takip.Models;

namespace otomobil_takip.Repositories
{
    public class MusteriRepository
    {
        public List<Musteri> TumunuGetir()
        {
            List<Musteri> liste = new List<Musteri>();
            string sql = "SELECT Id, AdSoyad, Telefon, Notlar FROM musteriler ORDER BY AdSoyad ASC";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        liste.Add(SatirdanMusteri(reader));
                    }
                }
            }
            return liste;
        }

        public List<Musteri> Ara(string aramaMetni)
        {
            List<Musteri> liste = new List<Musteri>();
            string sql = @"SELECT Id, AdSoyad, Telefon, Notlar
                           FROM musteriler
                           WHERE AdSoyad LIKE @arama OR Telefon LIKE @arama
                           ORDER BY AdSoyad ASC";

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
                            liste.Add(SatirdanMusteri(reader));
                        }
                    }
                }
            }
            return liste;
        }

        public Musteri IdIleGetir(int id)
        {
            string sql = "SELECT Id, AdSoyad, Telefon, Notlar FROM musteriler WHERE Id = @id";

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
                            return SatirdanMusteri(reader);
                        }
                    }
                }
            }
            return null;
        }

        public bool TelefonVarMi(string telefon, int haricId = 0)
        {
            string sql = "SELECT COUNT(*) FROM musteriler WHERE Telefon = @telefon AND Id <> @haricId";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@telefon", (telefon ?? string.Empty).Trim());
                    cmd.Parameters.AddWithValue("@haricId", haricId);
                    int adet = Convert.ToInt32(cmd.ExecuteScalar());
                    return adet > 0;
                }
            }
        }

        public int Ekle(Musteri musteri)
        {
            string sql = @"INSERT INTO musteriler (AdSoyad, Telefon, Notlar)
                           VALUES (@adSoyad, @telefon, @notlar);
                           SELECT LAST_INSERT_ID();";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad.Trim());
                    cmd.Parameters.AddWithValue("@telefon", musteri.Telefon.Trim());
                    cmd.Parameters.AddWithValue("@notlar",
                        string.IsNullOrWhiteSpace(musteri.Notlar) ? (object)DBNull.Value : musteri.Notlar.Trim());
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool Guncelle(Musteri musteri)
        {
            string sql = @"UPDATE musteriler
                           SET AdSoyad = @adSoyad, Telefon = @telefon, Notlar = @notlar
                           WHERE Id = @id";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@adSoyad", musteri.AdSoyad.Trim());
                    cmd.Parameters.AddWithValue("@telefon", musteri.Telefon.Trim());
                    cmd.Parameters.AddWithValue("@notlar",
                        string.IsNullOrWhiteSpace(musteri.Notlar) ? (object)DBNull.Value : musteri.Notlar.Trim());
                    cmd.Parameters.AddWithValue("@id", musteri.Id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Sil(int id)
        {
            string sql = "DELETE FROM musteriler WHERE Id = @id";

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

        private Musteri SatirdanMusteri(MySqlDataReader reader)
        {
            return new Musteri
            {
                Id = reader.GetInt32("Id"),
                AdSoyad = reader.GetString("AdSoyad"),
                Telefon = reader.GetString("Telefon"),
                Notlar = reader.IsDBNull(reader.GetOrdinal("Notlar")) ? string.Empty : reader.GetString("Notlar")
            };
        }
    }
}