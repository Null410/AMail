using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Pop3;
using MailKit.Search;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMail
{
    class Client
    {
        private static Client instance;
        private static Inbox inbox;
        private Client()
        {
            if (inbox is null) throw new Exception("Параметры почтового ящика не заполнены!");
        }
        /// <summary>
        /// Задать параметры перед созданием экземпляра класса!
        /// </summary>
        /// <param name="inbox">Параметры почтового ящика</param>
        static public void SetInboxParameters(Inbox inbox)
        {
            Client.inbox = inbox;
            instance = null;
        }
        public static Client GetInstance()
        {
            if (instance is null)
            {
                instance = new Client();
            }
            return instance;
        }
        public List<MimeMessage> LoginFirst()
        {
            var messages = new List<MimeMessage>();
            using (var client = new ImapClient())
            {
                using (var clientPOP = new Pop3Client())
                {
                    clientPOP.Connect(inbox.ServerPOP3, inbox.PortPOP3,
                        SecureSocketOptions.SslOnConnect);
                    client.Connect(inbox.ServerIMAP, inbox.PortIMAP,
                        SecureSocketOptions.SslOnConnect);
                    var password = Encoding.Default.GetString(inbox.Password);
                    clientPOP.Authenticate(inbox.Login, password);
                    client.Authenticate(inbox.Login, password);
                    for (int i = 0; i < clientPOP.Count; i++)
                    {
                        clientPOP.DeleteMessage(i);
                    }
                    clientPOP.Disconnect(true);
                }
                client.Inbox.Open(FolderAccess.ReadOnly);
                Helper.CreateDirs(inbox.Login);
                var uids = new List<UniqueId>(client.Inbox.Search(SearchQuery.All));
                int lettersCount = 50;
                if (uids.Count > lettersCount)
                {
                    uids = uids.GetRange(uids.Count - lettersCount, lettersCount);
                }
                foreach (var uid in uids)
                {
                    messages.Add(client.Inbox.GetMessage(uid));
                }
                client.Disconnect(true);
            }
            return messages;
        }
        public static void TryLogin(Inbox inbox)
        {
            using (var client = new ImapClient())
            {
                client.Connect(inbox.ServerIMAP, inbox.PortIMAP,
                        SecureSocketOptions.SslOnConnect);
                var password = Encoding.Default.GetString(inbox.Password);
                client.Authenticate(inbox.Login, password);
                client.Disconnect(true);
            }
        }
        public List<MimeMessage> GetNewMessages()
        {
            var messages = new List<MimeMessage>();
            using (var client = new Pop3Client())
            {
                client.Connect(inbox.ServerPOP3, inbox.PortPOP3,
                        SecureSocketOptions.SslOnConnect);
                var password = Encoding.Default.GetString(inbox.Password);
                client.Authenticate(inbox.Login, password);
                for (int i = 0; i < client.Count; i++)
                {
                    messages.Add(client.GetMessage(i));
                    client.DeleteMessage(i);
                }
                client.Disconnect(true);
                return messages;
            }
        }
        public Inbox GetInbox(int id)
        {
            return null;
        }        
    }
}
