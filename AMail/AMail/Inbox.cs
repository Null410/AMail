using System;

namespace AMail
{   
    public class Inbox
    {
        public string Login;
        public byte[] Password;
        public string ServerIMAP;
        public string ServerSMTP;
        public string ServerPOP3;
        public int PortIMAP;
        public int PortSMTP;
        public int PortPOP3;
        public Inbox(string login, byte[] password, string serverIMAP, string serverSMTP, 
            string serverPOP3, int portIMAP, int portSMTP, int portPOP3)
        {
            Login = login;
            Password = password;
            ServerIMAP = serverIMAP;
            ServerSMTP = serverSMTP;
            ServerPOP3 = serverPOP3;
            PortIMAP = portIMAP;
            PortSMTP = portSMTP;
            PortPOP3 = portPOP3;
        }
        public Inbox() { }
    }
}
