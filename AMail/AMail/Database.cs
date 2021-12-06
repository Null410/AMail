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
        public int AddInbox(Inbox inbox, int lastUID, string publicECP,
            string privateECP, SqlTransaction transaction)
        {
            var sql = "SELECT NEXT VALUE FOR seq_inbox";
            var cmd = new SqlCommand(sql, connection);
            cmd.Transaction = transaction;
            var id = Int32.Parse(cmd.ExecuteScalar().ToString());
            sql = "INSERT INTO inboxes (id, login, password, " +
                " imap_server, smtp_server, pop3_server," +
                " imap_port, smtp_port, pop3_port, last_uid," +
                " ecp_public_path, ecp_private_path)" +
                " VALUES (@id, @login, @password," +
                " @imap_server, @smtp_server, @pop3_server," +
                " @imap, @smtp, @pop3, @lastUID," +
                " @publicECP, @privateECP)";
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
            cmd.Parameters.AddWithValue("@lastUID", lastUID);
            cmd.Parameters.AddWithValue("@publicECP", publicECP);
            cmd.Parameters.AddWithValue("@privateECP", privateECP);
            cmd.ExecuteNonQuery();
            return id;
        }
        public void ChangeInbox(int inboxId, Inbox inbox)
        {
            var sql = "UPDATE inboxes SET" +
                " password = @password," +
                " imap_server = @imap_server," +
                " smtp_server = @smtp_server," +
                " pop3_server = @pop3_server," +
                " imap_port = @imap," +
                " smtp_port = @smtp," +
                " pop3_port = @pop3" +
                " WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", inboxId);
            cmd.Parameters.AddWithValue("@password", inbox.Password);
            cmd.Parameters.AddWithValue("@imap_server", inbox.ServerIMAP);
            cmd.Parameters.AddWithValue("@smtp_server", inbox.ServerSMTP);
            cmd.Parameters.AddWithValue("@pop3_server", inbox.ServerPOP3);
            cmd.Parameters.AddWithValue("@imap", inbox.PortIMAP);
            cmd.Parameters.AddWithValue("@smtp", inbox.PortSMTP);
            cmd.Parameters.AddWithValue("@pop3", inbox.PortPOP3);
            cmd.ExecuteNonQuery();
        }
        public int GetLastUID(int inboxId, SqlTransaction transaction)
        {
            var sql = "SELECT last_uid FROM inboxes WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Transaction = transaction;
            cmd.Parameters.AddWithValue("@id", inboxId);
            return (int) cmd.ExecuteScalar();
        }
        public void ChangeLastUID(int inboxId, int lastUID, SqlTransaction transaction = null)
        {
            var sql = "UPDATE inboxes SET" +
                " last_uid = @lastUID" +
                " WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            if (transaction != null)
            {
                cmd.Transaction = transaction;
            }
            cmd.Parameters.AddWithValue("@id", inboxId);
            cmd.Parameters.AddWithValue("@lastUID", lastUID);
            cmd.ExecuteNonQuery();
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
        public string GetBoxName(int boxId)
        {
            var sql = $"SELECT name FROM boxes WHERE id = {boxId}";
            var cmd = new SqlCommand(sql, connection);
            return Convert.ToString(cmd.ExecuteScalar());
        }
        public void DeleteLetter(int letterId)
        {
            var sql = $"DELETE FROM letters WHERE id = {letterId}";
            var cmd = new SqlCommand(sql, connection);
            cmd.ExecuteNonQuery();
        }
        public void ChangeLetterBox(int letterId, int boxId, SqlTransaction transaction = null)
        {
            var sql = "UPDATE letters SET" +
                " box_id = @boxId" +
                " WHERE id = @id";
            var cmd = new SqlCommand(sql, connection); 
            if (transaction != null)
                cmd.Transaction = transaction;
            cmd.Parameters.AddWithValue("@id", letterId);
            cmd.Parameters.AddWithValue("@boxId", boxId);
            cmd.ExecuteNonQuery();
        }
        public Inbox GetInbox(int id)
        {
            var inbox = new Inbox();
            var sql = $"SELECT login, password, imap_server, smtp_server, pop3_server," +
                $"imap_port, smtp_port, pop3_port FROM inboxes WHERE id = {id}";
            var cmd = new SqlCommand(sql, connection);
            using(var reader = cmd.ExecuteReader())
            {
                
                if (reader.Read())
                {
                    inbox.Login = reader.GetString(0);
                    inbox.Password = (byte[])reader.GetValue(1);
                    inbox.ServerIMAP = reader.GetString(2);
                    inbox.ServerSMTP = reader.GetString(3);
                    inbox.ServerPOP3 = reader.GetString(4);
                    inbox.PortIMAP = reader.GetInt32(5);
                    inbox.PortSMTP = reader.GetInt32(6);
                    inbox.PortPOP3 = reader.GetInt32(7);
                }
                reader.Close();
            }
            return inbox;
        }
        public string GetInboxLogin (int inboxId)
        {
            var sql = "SELECT login FROM inboxes WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", inboxId);
            return Convert.ToString(cmd.ExecuteScalar());
        }
        public void AddLetter(int letterId, int inboxId, string subject,
            string address, int boxId, string messagePath, SqlTransaction transaction = null)
        {
            var sql = "INSERT INTO letters (id, inbox_id, subject, address," +
                " box_id, message_path)" +
                " VALUES (@id, @inbox_id, @subject, @address, @box_id, @messagePath)";
            var cmd = new SqlCommand(sql, connection);
            if (transaction != null)
                cmd.Transaction = transaction;
            cmd.Parameters.AddWithValue("@id", letterId);
            cmd.Parameters.AddWithValue("@inbox_id", inboxId);
            cmd.Parameters.AddWithValue("@subject", subject);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.Parameters.AddWithValue("@box_id", boxId);
            cmd.Parameters.AddWithValue("@messagePath", messagePath);
            cmd.ExecuteNonQuery();
        }
        public void UpdateLetter(int letterId, string subject, string address,
            SqlTransaction transaction = null)
        {
            var sql = "UPDATE letters SET" +
                " subject = @subject," +
                " address = @address" +
                " WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            if (transaction != null)
                cmd.Transaction = transaction;
            cmd.Parameters.AddWithValue("@id", letterId);
            cmd.Parameters.AddWithValue("@subject", subject);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.ExecuteNonQuery();
        }
        public string GetLetterPath(int letterId)
        {
            var sql = "SELECT message_path FROM letters WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", letterId);
            var path = cmd.ExecuteScalar();
            return Convert.ToString(path); 
        }
        public bool IsSentLetter(int letterId)
        {
            var sql = "SELECT is_sent FROM letters WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", letterId);
            var isSent = cmd.ExecuteScalar();
            return Convert.ToBoolean(isSent);
        }
        public List<string> GetFriendsWithOutKey(int inboxId)
        {
            var friends = new List<string>();
            var sql = "SELECT address FROM friends WHERE inbox_id = @inboxId" +
                " AND  out_public_key_path IS NOT NULL";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@inboxId", inboxId);
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    friends.Add(reader.GetString(0));
                }
                reader.Close();
            }  
            return friends;
        }
        public int GetFriendId(string address, int inboxId)
        {
            var sql = "SELECT id FROM friends" +
                " WHERE address = @address AND inbox_id = @inboxId";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.Parameters.AddWithValue("@inboxId", inboxId);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
        public string GetPublicInKeyPath(int friendId)
        {
            var sql = "SELECT in_public_key_path FROM friends" +
                " WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", friendId);
            return Convert.ToString(cmd.ExecuteScalar());
        }
        public string GetPrivateInKeyPath(int friendId)
        {
            var sql = "SELECT in_private_key_path FROM friends" +
                " WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", friendId);
            return Convert.ToString(cmd.ExecuteScalar());
        }
        public string GetPublicOutKeyPath(int friendId)
        {
            var sql = "SELECT out_public_key_path FROM friends" +
                " WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", friendId);
            return Convert.ToString(cmd.ExecuteScalar());
        }
        public string GetPublicECPPath(int inboxId)
        {
            var sql = "SELECT ecp_public_path FROM inboxes" +
                " WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", inboxId);
            return Convert.ToString(cmd.ExecuteScalar());
        }
        public string GetPrivateECPPath(int inboxId)
        {
            var sql = "SELECT ecp_private_path FROM inboxes" +
                " WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", inboxId);
            return Convert.ToString(cmd.ExecuteScalar());
        }
        public int AddFriend(int inboxId, string address, string inPublicKeyPath,
            string inPrivateKeyPath, SqlTransaction transaction = null)
        {
            var sql = "SELECT NEXT VALUE FOR seq_friend";
            var cmd = new SqlCommand(sql, connection);
            if (transaction != null)
                cmd.Transaction = transaction;
            var id = Int32.Parse(cmd.ExecuteScalar().ToString());
            sql = "INSERT INTO friends (id, address, in_public_key_path," +
                " in_private_key_path, inbox_id)" +
                " VALUES (@id, @address, @inPublicKeyPath," +
                " @inPrivateKeyPath, @inboxId)";
            cmd = new SqlCommand(sql, connection);
            if (transaction != null)
                cmd.Transaction = transaction;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.Parameters.AddWithValue("@inPublicKeyPath", inPublicKeyPath);
            cmd.Parameters.AddWithValue("@inPrivateKeyPath", inPrivateKeyPath);
            cmd.Parameters.AddWithValue("@inboxId", inboxId);
            cmd.ExecuteNonQuery();
            return id;
        }
        public int AddFriend(int inboxId, string address,
            string outPublicKeyPath, SqlTransaction transaction = null)
        {
            var sql = "SELECT NEXT VALUE FOR seq_friend";
            var cmd = new SqlCommand(sql, connection);
            if (transaction != null)
                cmd.Transaction = transaction;
            var id = Int32.Parse(cmd.ExecuteScalar().ToString());
            sql = "INSERT INTO friends (id, address, out_public_key_path, inbox_id)" +
                " VALUES (@id, @address, @outPublicKeyPath, @inboxId)";
            cmd = new SqlCommand(sql, connection);
            if (transaction != null)
                cmd.Transaction = transaction;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.Parameters.AddWithValue("@outPublicKeyPath", outPublicKeyPath);
            cmd.Parameters.AddWithValue("@inboxId", inboxId);
            cmd.ExecuteNonQuery();
            return id;
        }
        public void UpdateFriendInKeys(int id, string inPublicKeyPath, string inPrivateKeyPath,
            SqlTransaction transaction = null)
        {
            var sql = "UPDATE friends SET" +
                " in_public_key_path = @inPublicKeyPath," +
                " in_private_key_path = @inPrivateKeyPath" +
                " WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            if (transaction != null)
                cmd.Transaction = transaction;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@inPublicKeyPath", inPublicKeyPath);
            cmd.Parameters.AddWithValue("@inPrivateKeyPath", inPrivateKeyPath);
            cmd.ExecuteNonQuery();
        }
        public void UpdateFriendOutKey(int id, string outPublicKeyPath,
            SqlTransaction transaction = null)
        {
            var sql = "UPDATE friends SET" +
                " out_public_key_path = @outPublicKeyPath" + 
                " WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            if (transaction != null)
                cmd.Transaction = transaction;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@outPublicKeyPath", outPublicKeyPath);
            cmd.ExecuteNonQuery();
        }
        public List<IndexItem> GetInboxesPasswords()
        {
            var inboxes = new List<IndexItem>();
            var sql = "SELECT id, password FROM inboxes";
            var cmd = new SqlCommand(sql, connection);
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    inboxes.Add(new IndexItem(reader.GetInt32(0),
                        (byte[])reader.GetValue(1)));
                }
                reader.Close();
            }
            return inboxes;
        }
        public void SetInboxPassword(int inboxId, byte[] newPassword, SqlTransaction transaction)
        {
            var sql = "UPDATE inboxes SET" +
                " password = @password" +
                " WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Transaction = transaction;
            cmd.Parameters.AddWithValue("@id", inboxId);
            cmd.Parameters.AddWithValue("@password", newPassword);
            cmd.ExecuteNonQuery();
        }
        public void UpdateECPKeys(int inboxId, string publicECP,
            string privateECP, SqlTransaction transaction)
        {
            var sql = "UPDATE inboxes SET" +
                " ecp_public_path = @publicECP," +
                " ecp_private_path = @privateECP" +
                " WHERE id = @id";
            var cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", inboxId);
            cmd.Parameters.AddWithValue("@publicECP", publicECP);
            cmd.Parameters.AddWithValue("@privateECP", privateECP);
        }
    }
}
