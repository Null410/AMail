using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace AMail
{
    static class Helper
    {
        public const string IndoxesDir = "Inboxes";
        public const string ECPKeys = "ECPKeys";
        public const string SystemFile = "SystemData.dat";
        public const string HeaderEncrypt = "X-Encrypted";
        public const string HeaderECPSign = "X-ECP";
        public const string HeaderECPKey = "X-ECPKey";
        public const string HeaderKeyRequest = "X-KeyRequest";
        public const string HeaderKeySent = "X-KeySent";

        public const string PublicInKey = "publicIn.key";
        public const string PrivateInKey = "privateIn.key";
        public const string PublicOutKey = "publicOut.key";
        public const string PublicSignKey = "publicSign.key";
        public const string PrivateSignKey = "privateSign.key";

        public const string Incoming = "Входящие";
        public const string Outbox = "Отправленные";
        public const string Drafts = "Черновики";
        public const string Trash = "Корзина";

        public const int ImapPort = 993;
        public const int SmtpPort = 465;
        public const int Pop3Port = 995;
        public static string GetInboxDir(string login)
        {
            return $@"{IndoxesDir}\{login}";
        }
        /// <summary>
         /// Создает/пересоздает каталог папок для пользователя, включая корневую папку аккаунта
         /// </summary>
         /// <param name="login">Логин аккаунта</param>
        public static void CreateDirs(string login)
        {
            var inboxDir = GetInboxDir(login);
            if (Directory.Exists(inboxDir))
            {
                Directory.Delete(inboxDir, true);
            }
            Directory.CreateDirectory(inboxDir);
            Directory.CreateDirectory($@"{inboxDir}\{ECPKeys}");
        }
        public static string GetECPDir(string login)
        {
            return Path.Combine(GetInboxDir(login), ECPKeys);
        }
        /// <summary>
        /// Создает директорию по указанному пути, если не существует
        /// </summary>
        /// <param name="dir"></param>
        public static void CreateDir(string dir)
        {
            if (Directory.Exists(dir)) return;
            Directory.CreateDirectory(dir);
        }
        public static string GetFriendDir(string login, string friend)
        {
            return Path.Combine(GetInboxDir(login), friend);
        }
        public static string GetKeyPath(string friendDir, string keyName)
        {
            return Path.Combine(friendDir, keyName);
        }
        public static void DeleteIboxDir(string login)
        {
            var inboxDir = GetInboxDir(login);
            if (Directory.Exists(inboxDir))
            {
                Directory.Delete(inboxDir, true);
            }
        }
        public static void DeleteLetter(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        public static List<string> GetBoxes()
        {
            return new List<string>() 
            {
                Incoming, Outbox, Drafts, Trash
            };
        }
        public static List<string> GetServers()
        {
            return new List<string>()
            {
                "gmail.com","mail.ru","yandex.ru"
            };
        }
        public static List<int> GetImapPorts() 
        { 
            return new List<int>() { 993, 143 };
        }
        public static List<int> GetSmtpPorts()
        {
            return new List<int>() { 465, 587, 25 };
        }
        public static List<int> GetPop3Ports()
        {
            return new List<int>() { 995, 110 };
        }
        public static bool CompareByteArray(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i]) return false;
            }
            return true;
        }
        public static byte[] GetHash(string value, HashFunction hashFunction)
        {
            HashAlgorithm hashAlgorithm;
            switch (hashFunction)
            {
                case HashFunction.SHA512:
                    hashAlgorithm = SHA512.Create();
                    break;
                case HashFunction.SHA256:
                    hashAlgorithm = SHA256.Create();
                    break;
                default:
                    throw new Exception("Hash algorithm is not supported!");
            }
            return hashAlgorithm.ComputeHash(Encoding.Default.GetBytes(value));
        }
        public static bool CompareWithHash(byte[] hash, string value, HashFunction hashFunction)
        {
            HashAlgorithm hashAlgorithm;
            switch (hashFunction)
            {
                case HashFunction.SHA512:
                    hashAlgorithm = SHA512.Create();
                    break;
                case HashFunction.SHA256:
                    hashAlgorithm = SHA256.Create();
                    break;
                default:
                    throw new Exception("Hash algorithm is not supported!");
            }
            return CompareByteArray(hash,
                hashAlgorithm.ComputeHash(Encoding.Default.GetBytes(value)));
        }
    }
    enum HashFunction
    {
        SHA512,
        SHA256
    }
}
