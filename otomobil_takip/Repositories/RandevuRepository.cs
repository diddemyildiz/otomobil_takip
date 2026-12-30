using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using otomobil_takip.Models;

namespace otomobil_takip.Repositories
{
    public class RandevuRepository
    {
        public List<Randevu> TumunuGetir()
        {
            List<Randevu> liste = new List<Randevu>();
            string sql = @"SELECT r.Id, r.AracId, r.HizmetId, r.RandevuTarihi, r.Durum, r.SikayetAciklama,
                                  a.Plaka, m.AdSoyad AS MusteriAdi, m.Telefon, h.HizmetAdi
                           FROM randevular r
                           INNER JOIN araclar a ON r.AracId = a.Id
                           INNER JOIN musteriler m ON a.MusteriId = m.Id
                           INNER JOIN hizmetler h ON r.HizmetId = h.Id
                           ORDER BY r.RandevuTarihi DESC";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        liste.Add(SatirdanRandevu(reader));
                    }
                }
            }
            return liste;
        }

        public List<Randevu> Filtrele(string aramaMetni, string durum, DateTime? baslangic, DateTime? bitis)
        {
            List<Randevu> liste = new List<Randevu>();
            string sql = @"SELECT r.Id, r.AracId, r.HizmetId, r.RandevuTarihi, r.Durum, r.SikayetAciklama,
                                  a.Plaka, m.AdSoyad AS MusteriAdi, m.Telefon, h.HizmetAdi
                           FROM randevular r
                           INNER JOIN araclar a ON r.AracId = a.Id
                           INNER JOIN musteriler m ON a.MusteriId = m.Id
                           INNER JOIN hizmetler h ON r.HizmetId = h.Id
                           WHERE 1 = 1";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    cmd.Connection = conn;

                    if (!string.IsNullOrWhiteSpace(aramaMetni))
                    {
                        sql += " AND (a.Plaka LIKE @arama OR m.AdSoyad LIKE @arama OR m.Telefon LIKE @arama OR h.HizmetAdi LIKE @arama)";
                        cmd.Parameters.AddWithValue("@arama", "%" + aramaMetni.Trim() + "%");
                    }

                    if (!string.IsNullOrWhiteSpace(durum) && durum != "Tümü" && durum != "Tumu")
                    {
                        sql += " AND r.Durum = @durum";
                        cmd.Parameters.AddWithValue("@durum", durum);
                    }

                    if (baslangic.HasValue)
                    {
                        sql += " AND r.RandevuTarihi >= @baslangic";
                        cmd.Parameters.AddWithValue("@baslangic", baslangic.Value.Date);
                    }

                    if (bitis.HasValue)
                    {
                        sql += " AND r.RandevuTarihi < @bitis";
                        cmd.Parameters.AddWithValue("@bitis", bitis.Value.Date.AddDays(1));
                    }

                    sql += " ORDER BY r.RandevuTarihi DESC";
                    cmd.CommandText = sql;

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(SatirdanRandevu(reader));
                        }
                    }
                }
            }
            return liste;
        }

        public List<Randevu> TariheGoreGetir(DateTime tarih)
        {
            return Filtrele(string.Empty, string.Empty, tarih, tarih);
        }

        public Randevu IdIleGetir(int id)
        {
            string sql = @"SELECT r.Id, r.AracId, r.HizmetId, r.RandevuTarihi, r.Durum, r.SikayetAciklama,
                                  a.Plaka, m.AdSoyad AS MusteriAdi, m.Telefon, h.HizmetAdi
                           FROM randevular r
                           INNER JOIN araclar a ON r.AracId = a.Id
                           INNER JOIN musteriler m ON a.MusteriId = m.Id
                           INNER JOIN hizmetler h ON r.HizmetId = h.Id
                           WHERE r.Id = @id";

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
                            return SatirdanRandevu(reader);
                        }
                    }
                }
            }
            return null;
        }

        public bool CakismaVarMi(DateTime randevuTarihi, int haricId = 0)
        {
            string sql = @"SELECT COUNT(*)
                           FROM randevular
                           WHERE Durum <> 'Iptal'
                             AND Id <> @haricId
                             AND ABS(TIMESTAMPDIFF(MINUTE, RandevuTarihi, @tarih)) < 30";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tarih", randevuTarihi);
                    cmd.Parameters.AddWithValue("@haricId", haricId);
                    int adet = Convert.ToInt32(cmd.ExecuteScalar());
                    return adet > 0;
                }
            }
        }

        public int Ekle(Randevu randevu)
        {
            string sql = @"INSERT INTO randevular (AracId, HizmetId, RandevuTarihi, Durum, SikayetAciklama)
                           VALUES (@aracId, @hizmetId, @tarih, @durum, @sikayet);
                           SELECT LAST_INSERT_ID();";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@aracId", randevu.AracId);
                    cmd.Parameters.AddWithValue("@hizmetId", randevu.HizmetId);
                    cmd.Parameters.AddWithValue("@tarih", randevu.RandevuTarihi);
                    cmd.Parameters.AddWithValue("@durum", string.IsNullOrWhiteSpace(randevu.Durum) ? "Bekliyor" : randevu.Durum);
                    cmd.Parameters.AddWithValue("@sikayet",
                        string.IsNullOrWhiteSpace(randevu.SikayetAciklama) ? (object)DBNull.Value : randevu.SikayetAciklama.Trim());
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool Guncelle(Randevu randevu)
        {
            string sql = @"UPDATE randevular
                           SET AracId = @aracId,
                               HizmetId = @hizmetId,
                               RandevuTarihi = @tarih,
                               Durum = @durum,
                               SikayetAciklama = @sikayet
                           WHERE Id = @id";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@aracId", randevu.AracId);
                    cmd.Parameters.AddWithValue("@hizmetId", randevu.HizmetId);
                    cmd.Parameters.AddWithValue("@tarih", randevu.RandevuTarihi);
                    cmd.Parameters.AddWithValue("@durum", string.IsNullOrWhiteSpace(randevu.Durum) ? "Bekliyor" : randevu.Durum);
                    cmd.Parameters.AddWithValue("@sikayet",
                        string.IsNullOrWhiteSpace(randevu.SikayetAciklama) ? (object)DBNull.Value : randevu.SikayetAciklama.Trim());
                    cmd.Parameters.AddWithValue("@id", randevu.Id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DurumGuncelle(int id, string yeniDurum)
        {
            string sql = "UPDATE randevular SET Durum = @durum WHERE Id = @id";

            using (MySqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@durum", yeniDurum);
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Sil(int id)
        {
            string sql = "DELETE FROM randevular WHERE Id = @id";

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

        private Randevu SatirdanRandevu(MySqlDataReader reader)
        {
            return new Randevu
            {
                Id = reader.GetInt32("Id"),
                AracId = reader.GetInt32("AracId"),
                HizmetId = reader.GetInt32("HizmetId"),
                RandevuTarihi = reader.GetDateTime("RandevuTarihi"),
                Durum = reader.IsDBNull(reader.GetOrdinal("Durum")) ? "Bekliyor" : reader.GetString("Durum"),
                SikayetAciklama = reader.IsDBNull(reader.GetOrdinal("SikayetAciklama")) ? string.Empty : reader.GetString("SikayetAciklama"),
                Plaka = reader.IsDBNull(reader.GetOrdinal("Plaka")) ? string.Empty : reader.GetString("Plaka"),
                MusteriAdi = reader.IsDBNull(reader.GetOrdinal("MusteriAdi")) ? string.Empty : reader.GetString("MusteriAdi"),
                Telefon = reader.IsDBNull(reader.GetOrdinal("Telefon")) ? string.Empty : reader.GetString("Telefon"),
                HizmetAdi = reader.IsDBNull(reader.GetOrdinal("HizmetAdi")) ? string.Empty : reader.GetString("HizmetAdi")
            };
        }
    }
}