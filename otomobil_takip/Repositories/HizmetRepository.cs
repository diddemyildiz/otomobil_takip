using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using otomobil_takip.Models;

namespace otomobil_takip.Repositories
{
    public class HizmetRepository
    {
        public List<Hizmet> TumunuGetir()
        {
            List<Hizmet> liste = new List<Hizmet>();
            string sql = "SELECT Id, HizmetAdi, TahminiSureDk, TahminiUcret FROM hizmetler ORDER BY HizmetAdi ASC";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        liste.Add(SatirdanHizmet(reader));
                    }
                }
            }
            return liste;
        }

        public int Ekle(Hizmet hizmet)
        {
            string sql = @"INSERT INTO hizmetler (HizmetAdi, TahminiSureDk, TahminiUcret)
                           VALUES (@hizmetAdi, @sure, @ucret);
                           SELECT LAST_INSERT_ID();";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@hizmetAdi", hizmet.HizmetAdi.Trim());
                    cmd.Parameters.AddWithValue("@sure", hizmet.TahminiSureDk);
                    cmd.Parameters.AddWithValue("@ucret", hizmet.TahminiUcret);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool Guncelle(Hizmet hizmet)
        {
            string sql = @"UPDATE hizmetler
                           SET HizmetAdi = @hizmetAdi, TahminiSureDk = @sure, TahminiUcret = @ucret
                           WHERE Id = @id";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@hizmetAdi", hizmet.HizmetAdi.Trim());
                    cmd.Parameters.AddWithValue("@sure", hizmet.TahminiSureDk);
                    cmd.Parameters.AddWithValue("@ucret", hizmet.TahminiUcret);
                    cmd.Parameters.AddWithValue("@id", hizmet.Id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Sil(int id)
        {
            string sql = "DELETE FROM hizmetler WHERE Id = @id";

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

        private Hizmet SatirdanHizmet(MySqlDataReader reader)
        {
            return new Hizmet
            {
                Id = reader.GetInt32("Id"),
                HizmetAdi = reader.GetString("HizmetAdi"),
                TahminiSureDk = reader.IsDBNull(reader.GetOrdinal("TahminiSureDk")) ? 60 : reader.GetInt32("TahminiSureDk"),
                TahminiUcret = reader.IsDBNull(reader.GetOrdinal("TahminiUcret")) ? 0m : reader.GetDecimal("TahminiUcret")
            };
        }
    }
}