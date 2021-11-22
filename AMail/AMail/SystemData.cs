using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace AMail
{
    [Serializable]
    public class SystemData
    {
        private byte[] PasswordHash { get; set; }
        public List<Inbox> Inboxes { get; private set; }
        public int SelectedInboxId { get; private set; }
        [NonSerialized]
        private string clientPassword;
        public SystemData(string password)
        {
            clientPassword = password;
            PasswordHash = Helper.GetHash(clientPassword, HashFunction.SHA512);
            Inboxes = new List<Inbox>();
            SelectedInboxId = -1;
        }
        public bool TrySetPassword(string password)
        {
            if (Helper.CompareWithHash(PasswordHash, password, HashFunction.SHA512))
            {
                clientPassword = password;
                return true;
            }
            return false;
        }
        public static SystemData LoadData()
        {
            using (FileStream fs = new FileStream(Helper.SystemFile, FileMode.Open))
            {
                var formatter = new BinaryFormatter();
                return (SystemData)formatter.Deserialize(fs);
            }
        }
        public void SaveData()
        {
            using (FileStream fs = new FileStream(Helper.SystemFile, FileMode.Create))
            {
                var formatter = new BinaryFormatter();
                formatter.Serialize(fs, this);
            }
        }
        public void ChangeInboxId(int id)
        {
            SelectedInboxId = Math.Min(Inboxes.Count - 1, id);
        }
        public bool ChangePassword(string oldPassword, string newPassword)
        {
            if (!String.Equals(oldPassword, clientPassword))
            {
                return false;
            }
            return true;
        }
        public byte[] GetInboxPassword(int inboxId)
        {
            var feistel = new Feistel(clientPassword);
            return feistel.Encrypt(Inboxes[inboxId].Password);
        }
        public void AddEncryptInbox(Inbox inbox)
        {
            var feistel = new Feistel(clientPassword);
            inbox.Password = feistel.Encrypt(inbox.Password);
            Inboxes.Add(inbox);
            SaveData();
        }
    }
    [Serializable]
    public class Inbox
    {
        public string Login;
        public byte[] Password;
        public EmailServers EmailServer;
        public int PortIMAP;
        public int PortSMTP;
        public int PortPOP3;
        public Inbox(string login, byte[] password, EmailServers emailServer, 
            int portIMAP, int portSMTP, int portPOP3)
        {
            Login = login;
            Password = password;
            EmailServer = emailServer;
            PortIMAP = portIMAP;
            PortSMTP = portSMTP;
            PortPOP3 = portPOP3;
        }
    }
    public enum EmailServers
    {
        [Description("gmail.com")]
        gmail,
        [Description("mail.ru")]
        mail,
        [Description("yandex.ru")]
        yandex
    }
}
