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
        public BoxNames boxNames { get; private set; }
        private Client()
        {
            if (inbox is null) throw new Exception("Параметры почтового ящика не заполнены!");
            SetServer(inbox.EmailServer);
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
        private void SetServer(string emailServer)
        {
            switch (emailServer)
            {
                case "gmail.com":
                    boxNames = new BoxNames()
                    {
                        Drafts = "[Gmail]/Drafts",
                        Sent = "[Gmail]/Sent Mail",
                        Trash = "[Gmail]/Trash"
                    };
                    break;
                case "mail.ru":
                    boxNames = new BoxNames()
                    {
                        Drafts = "Черновики",
                        Sent = "Отправленные",
                        Trash = "Корзина"
                    };
                    break;
                case "yandex.ru":
                    boxNames = new BoxNames()
                    {
                        Drafts = "Drafts",
                        Sent = "Sent",
                        Trash = "Trash"
                    };
                    break;
                default:
                    throw new Exception("Unknown email server!");
            }
        }
        public bool LoginFirst()
        {
            try
            {
                using (var client = new ImapClient())
                {
                    client.Connect($"imap.{inbox.EmailServer}", inbox.PortIMAP,
                        SecureSocketOptions.SslOnConnect);
                    client.Authenticate(inbox.Login, Encoding.Default.GetString(inbox.Password));
                    client.Inbox.Open(FolderAccess.ReadOnly);

                    client.Disconnect(true);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        
    }
    struct BoxNames
    {
        public string Drafts;
        public string Sent;
        public string Trash;
    }
}
