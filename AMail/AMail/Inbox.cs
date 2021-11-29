using System;

namespace AMail
{   
    public class Inbox
    {
        public string Login;
        public byte[] Password;
        public string EmailServer { get; private set; }
        public int PortIMAP;
        public int PortSMTP;
        public int PortPOP3;
        public Inbox(string login, byte[] password, string emailServer,
            int portIMAP, int portSMTP, int portPOP3)
        {
            Login = login;
            Password = password;
            SetServer(emailServer);
            PortIMAP = portIMAP;
            PortSMTP = portSMTP;
            PortPOP3 = portPOP3;
        }
        public void SetServer(string emailServer)
        {
            if (!Helper.GetServers().Contains(emailServer))
                throw new Exception("Unknown email server!");
            EmailServer = emailServer;
        }
    }
}
