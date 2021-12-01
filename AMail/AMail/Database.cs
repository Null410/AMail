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
                Integrated Security=True";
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
                var sql = "INSERT INTO servers (name) values (@name)";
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
        public void DeleteInbox(int id)
        {
            var cmd = new SqlCommand($"DELETE FROM inboxes WHERE id = {id};", connection);
            cmd.ExecuteNonQuery();
        }
        public bool IsExistsInbox(string login)
        {
            var sql = "SELECT COUNT(1) FROM inboxes WHERE login = @login";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@login", login);
            return (int)cmd.ExecuteScalar() != 0;
        }
        public int AddInbox(Inbox inbox, SqlTransaction transaction)
        {
            var sql = "SELECT NEXT VALUE FOR seq_inbox";
            var cmd = new SqlCommand(sql, connection);
            cmd.Transaction = transaction;
            var id = Int32.Parse(cmd.ExecuteScalar().ToString());
            sql = "INSERT INTO inboxes (id, login, password, " +
                " imap_server, smtp_server, pop3_server," +
                " imap_port, smtp_port, pop3_port)" +
                " VALUES (@id, @login, @password," +
                " @imap_server, @smtp_server, @pop3_server," +
                " @imap, @smtp, @pop3)";
            cmd = new SqlCommand(sql, connection);
            cmd.Transaction = transaction;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@login", inbox.Login);
            cmd.Parameters.AddWithValue("@password", inbox.Password);
            cmd.Parameters.AddWithValue("@imap_server", inbox.ServerIMAP);
            cmd.Parameters.AddWithValue("@smtp_server", inbox.ServerSMTP);
            cmd.Parameters.AddWithValue("@pop3_server", inbox.ServerPOP3);
            cmd.Parameters.AddWithValue("@imap", inbox.PortIMAP);
            cmd.Parameters.AddWithValue("@smtp", inbox.PortSMTP);
            cmd.Parameters.AddWithValue("@pop3", inbox.PortPOP3);
            cmd.ExecuteNonQuery();
            return id;
        }
        public int GetNewLetterId(SqlTransaction transaction = null)
        {
            var sql = "SELECT NEXT VALUE FOR seq_letter";
            var cmd = new SqlCommand(sql, connection);
            if (transaction != null)
            {
                cmd.Transaction = transaction;
            }
            return Int32.Parse(cmd.ExecuteScalar().ToString());
        }
        public int GetBoxId(string boxName, SqlTransaction transaction = null)
        {
            var sql = $"SELECT id FROM boxes WHERE name = N'{boxName}'";
            var cmd = new SqlCommand(sql, connection);
            if (transaction != null)
            {
                cmd.Transaction = transaction;
            }
            return (int)cmd.ExecuteScalar();
        }
    }
}
