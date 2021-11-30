using MailKit;
using MailKit.Net.Imap;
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
                client.Connect($"imap.{inbox.EmailServer}", inbox.PortIMAP,
                    SecureSocketOptions.SslOnConnect);
                client.Authenticate(inbox.Login, Encoding.Default.GetString(inbox.Password));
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
        
    }
}
