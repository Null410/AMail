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
    }
    [Serializable]
    public struct Inbox
    {
        public string Login;
        public string Password;
        public EmailServers EmailServer;
        public int PortIMAP;
        public int PortSMTP;
        public int PortPOP3;
    }
    public enum EmailServers
    {
        gmail,
        mail,
        yandex
    }
}
