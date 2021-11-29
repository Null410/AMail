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
        public int SelectedInboxId { get; set; }
        [NonSerialized]
        private string clientPassword;
        public SystemData(string password)
        {
            clientPassword = password;
            PasswordHash = Helper.GetHash(clientPassword, HashFunction.SHA512);
            SelectedInboxId = 0;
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
        public bool ChangePassword(string oldPassword, string newPassword)
        {
            if (!String.Equals(oldPassword, clientPassword))
            {
                return false;
            }
            //db
            return true;
        }
        public byte[] DecryptInboxPassword(byte[] encryptPassword)
        {
            var feistel = new Feistel(clientPassword);
            return feistel.Decrypt(encryptPassword);
        }
        public void AddEncryptInbox(Inbox inbox)
        {
            var feistel = new Feistel(clientPassword);
            inbox.Password = feistel.Encrypt(inbox.Password);
            //db
        }
    }
}
