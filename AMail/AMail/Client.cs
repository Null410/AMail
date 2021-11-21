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
            SetBoxNames(inbox.EmailServer);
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
        public void SetBoxNames(EmailServers emailServer)
        {
            switch (emailServer)
            {
                case EmailServers.gmail:
                    boxNames = new BoxNames()
                    {
                        Drafts = "[Gmail]/Drafts",
                        Sent = "[Gmail]/Sent Mail",
                        Trash = "[Gmail]/Trash"
                    };
                    break;
                case EmailServers.mail:
                    break;
                case EmailServers.yandex:
                    break;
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
