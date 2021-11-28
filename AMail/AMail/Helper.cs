using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography;
using System.Text;

namespace AMail
{
    static class Helper
    {
        public const string IndoxesDir = "Inboxes";
        public const string SystemFile = "SystemData.dat";
        public static List<string> GetBoxes()
        {
            return new List<string>(){
                "Входящие","Отправленные","Черновики", "Корзина"
            };
        }
        public static List<string> GetServers()
        {
            return new List<string>(){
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
        /// <summary>
        /// Получения описания Description значения enum
        /// </summary>
        /// <typeparam name="T">enum</typeparam>
        /// <param name="enumValue">значение enum</param>
        /// <returns></returns>
        public static string GetDescription<T>(this T enumValue)
            where T : struct, IConvertible
        {
            if (!typeof(T).IsEnum)
                return null;
            var description = enumValue.ToString();
            var fieldInfo = enumValue.GetType().GetField(description);
            if (fieldInfo != null)
            {
                var attributes = fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), true);
                if (attributes != null && attributes.Length > 0)
                {
                    description = ((DescriptionAttribute)attributes[0]).Description;
                }
            }
            return description;
        }
    }
    enum HashFunction
    {
        SHA512,
        SHA256
    }
}
