using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace AMail
{
    class Database
    {
        private static Database instance;
        public SqlConnection connection;
        private Database() 
        {
            var connString = @"Data Source=(LocalDB)\MSSQLLocalDB;
                AttachDbFilename=E:\Git\AMail\AMail\AMail\AMailDB.mdf;
                Integrated Security=True;Connect Timeout=30";
            connection = new SqlConnection(connString);
            try
            {
                connection.Open();
            }
            catch (Exception ex)
            {
                Clear();
                throw ex;
            }
        }

        public static Database GetInstance()
        {
            if (instance is null)
            {
                instance = new Database();
            }
            return instance;
        }
        public void Clear()
        {
            if (connection is null) return;
            if (connection.State != System.Data.ConnectionState.Closed)
                connection.Close();
            connection = null;
            instance = null;
        }
        /// <summary>
        /// Перезаполнение справочников
        /// </summary>
        public void FillLookupTables()
        {
            FillBoxes();
            FillSevers();
        }
        /// <summary>
        /// Перезаполнение справочника папок
        /// </summary>
        public void FillBoxes()
        {
            var cmd = new SqlCommand("DELETE FROM boxes;", connection);
            cmd.ExecuteNonQuery();

            foreach (var box in Helper.GetBoxes())
            {
                var sql = "INSERT INTO boxes (name) VALUES (@name)";
                cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@name", box);
                cmd.ExecuteNonQuery();
            }
        }
        /// <summary>
        /// Перезаполнение справочника серверов
        /// </summary>
        public void FillSevers() 
        {
            var cmd = new SqlCommand("DELETE FROM servers;", connection);
            cmd.ExecuteNonQuery();
            foreach (var server in Helper.GetServers())
            {
                var sql = "insert into servers (name) values (@name)";
                cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@name", server);
                cmd.ExecuteNonQuery();
            }
        }
        /// <summary>
        /// Удаление всех существующих ящиков
        /// </summary>
        public void DeleteInboxes()
        {
            var cmd = new SqlCommand("DELETE FROM inboxes;", connection);
            cmd.ExecuteNonQuery();
        }
    }
}
