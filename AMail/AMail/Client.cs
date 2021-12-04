using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Pop3;
using MailKit.Search;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using MailKit.Net.Smtp;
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
        public List<MimeMessage> LoginFirst(out int lastUID)
        {
            var messages = new List<MimeMessage>();
            using (var client = new ImapClient())
            {
                client.Connect(inbox.ServerIMAP, inbox.PortIMAP,
                        SecureSocketOptions.SslOnConnect);
                var password = Encoding.Default.GetString(inbox.Password);
                client.Authenticate(inbox.Login, password);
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
                lastUID = (int)uids[uids.Count - 1].Id;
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
        public List<MimeMessage> GetNewMessages(ref int lastUID)
        {
            var messages = new List<MimeMessage>();
            using (var client = new ImapClient())
            {
                client.Connect(inbox.ServerIMAP, inbox.PortIMAP,
                        SecureSocketOptions.SslOnConnect);
                var password = Encoding.Default.GetString(inbox.Password);
                client.Authenticate(inbox.Login, password);
                client.Inbox.Open(FolderAccess.ReadOnly);
                var uids = new List<UniqueId>(client.Inbox.Search(SearchQuery.All));
                int i = 0;
                foreach (var uid in uids)
                {
                    if (uid.Id > lastUID)
                    {
                        lastUID = (int) uid.Id;
                        break;
                    }
                    ++i;
                }
                int lettersCount = uids.Count - i;
                lastUID = (int)uids[uids.Count - 1].Id;
                uids = uids.GetRange(uids.Count - lettersCount, lettersCount);
                foreach (var uid in uids)
                {
                    messages.Add(client.Inbox.GetMessage(uid));
                }
                client.Disconnect(true);
            }
            return messages;
        }
        public void SendMessage(MimeMessage message)
        {
            using (var client = new SmtpClient())
            {
                client.Connect(inbox.ServerSMTP, inbox.PortSMTP, 
                    SecureSocketOptions.Auto);
                client.Authenticate(inbox.Login, Encoding.Default.GetString(inbox.Password));
                client.Send(message);
                client.Disconnect(true);
            }
            
        }
        public bool MessageToSent(MimeMessage message)
        {
            if (inbox.ServerSMTP.Equals("smtp.gmail.com")) 
                return true;
            var outBox = ServerOutboxName(inbox.ServerSMTP);
            try
            {
                using (var client = new ImapClient())
                {
                    client.Connect(inbox.ServerIMAP, inbox.PortIMAP,
                            SecureSocketOptions.SslOnConnect);
                    var password = Encoding.Default.GetString(inbox.Password);
                    client.Authenticate(inbox.Login, password);
                    var folder = client.GetFolder(outBox);
                    folder.Open(FolderAccess.ReadWrite);
                    folder.Append(message);
                    client.Disconnect(true);
                }
            }
            catch(Exception ex)
            {
                return false;
            }
            return true;
        }
        private string ServerOutboxName(string ServerSMTP)
        {
            string outBox = null;
            switch (ServerSMTP)
            {
                case "smtp.mail.ru":
                    outBox = "Отправленные";
                    break;
                case "smtp.yandex.ru":
                    outBox = "Sent";
                    break;
            }
            return outBox;
        }
    }
}
