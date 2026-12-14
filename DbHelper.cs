using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Data;
using Electrical_Store.Properties;

namespace Electrical_Store
{
    /// <summary>
    /// Вспомогательный класс для управления подключениями и выполнения запросов к базе данных MySQL.
    /// </summary>
    internal class DbHelper
    {
        /// <summary>
        /// Получает актуальную строку подключения из файла конфигурации App.config.
        /// </summary>
        public static string GetConnectionString()
        {
            string connStr = Properties.Settings.Default.MyDbConnectionString;

            if (string.IsNullOrEmpty(connStr))
                return "server=localhost;user=root;database=electrical store;password=root;";

            return connStr;
        }

        /// <summary>
        /// Создает и возвращает новый объект подключения к базе данных.
        /// </summary>
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(GetConnectionString());
        }

        /// <summary>
        /// Проверяет доступность базы данных. Возвращает true, если подключение успешно установлено.
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Выполняет SQL-запрос и возвращает результат в виде таблицы данных.
        /// </summary>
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

        /// <summary>
        /// Выполняет SQL-запрос (INSERT, UPDATE, DELETE) и возвращает количество затронутых строк.
        /// </summary>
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