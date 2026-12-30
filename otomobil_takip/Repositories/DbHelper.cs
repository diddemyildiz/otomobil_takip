using System;
using MySql.Data.MySqlClient;

namespace otomobil_takip.Repositories
{
    public static class DbHelper
    {
        private static readonly string ConnectionString =
            "Server=127.0.0.1;Port=3306;Database=otoservisdb;Uid=root;Pwd=;SslMode=Disabled;CharSet=utf8mb4;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        public static bool BaglantiTest(out string hataMesaji)
        {
            hataMesaji = string.Empty;
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                hataMesaji = ex.Message;
                return false;
            }
        }
    }
}