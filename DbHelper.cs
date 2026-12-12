using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Electrical_Store
{
    internal class DbHelper
    {
        /// <summary>
        /// Получает строку подключения из файла App.config.
        /// </summary>
        public static string GetConnectionString()
        {
            var settings = ConfigurationManager.ConnectionStrings["MyDbConnection"];
            if (settings != null)
                return settings.ConnectionString;

            // Значение по умолчанию, если в конфиге ничего нет
            return "server=localhost;user=root;database=electrical store;password=root;";
        }

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(GetConnectionString());
        }

        public static DataTable ExecuteQuery(string query)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(query, conn))
                {
                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public static int ExecuteNonQuery(string query)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new MySqlCommand(query, conn))
                {
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
