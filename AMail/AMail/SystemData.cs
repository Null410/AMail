using System;
using System.Collections.Generic;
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
        public byte[] PasswordHash { get; set; }
        public List<Inbox> Inboxes { get; set; }
        public int SelectedInboxId { get; private set; }
        public SystemData(string password)
        {
            PasswordHash = Helper.GetHash(password, HashFunction.SHA512);
            Inboxes = new List<Inbox>();
            SelectedInboxId = -1;
        }
        public bool ComparePassword(string password)
        {
            return Helper.CompareWithHash(PasswordHash, password, HashFunction.SHA512);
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
        public void ChangePassword(string oldPassword, string newPassword)
        {

        }
        public void GetInboxPassword(int inboxId, string clientPassword)
        {

        }
        public void AddInbox()
        {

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
        gmail,
        mail,
        yandex
    }
}
