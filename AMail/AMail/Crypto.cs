using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.IO;

namespace AMail
{
    static class Crypto
    {
        const int byteKeySize = 192 / 8;
        const int byteBlockSize = 64 / 8;
        const int RSAKeySize = 2048;
        public static byte[] GetRandomKey()
        {
            var rnd = new RNGCryptoServiceProvider();
            var result = new byte[byteKeySize];
            rnd.GetNonZeroBytes(result);
            return result;
        }
        public static void SaveRandomRSAKeys(string publicKeyPath, string privateKeyPath)
        {
            var RSA = new RSACryptoServiceProvider(RSAKeySize);
            File.WriteAllText(publicKeyPath, RSA.ToXmlString(false));
            File.WriteAllText(privateKeyPath, RSA.ToXmlString(true));
        }
        private static TripleDES CreateDes(byte[] symmetricKey, byte[] IV = null)
        {
            TripleDES des = new TripleDESCryptoServiceProvider();
            des.KeySize = 192;
            des.Key = symmetricKey;
            if (IV != null)
            {
                des.IV = IV;
            }
            des.Padding = PaddingMode.PKCS7;
            des.Mode = CipherMode.CBC;
            return des;
        }
        public static byte[] Encrypt(byte[] byteToEncrypt, byte[] symmetricKey)
        {
            using (MemoryStream msEncrypt = new MemoryStream())
            {
                var des = CreateDes(symmetricKey);
                ICryptoTransform transform = des.CreateEncryptor();
                //запомнить IV
                msEncrypt.Write(des.IV, 0, des.IV.Length);
                using (CryptoStream csEncrypted = new CryptoStream(msEncrypt,
                    transform, CryptoStreamMode.Write))
                {
                    csEncrypted.Write(byteToEncrypt, 0, byteToEncrypt.Length);
                }
                return msEncrypt.ToArray();
            }
        }
        public static byte[] Decrypt(byte[] byteToDecrypt, byte[] symmetricKey)
        {
            using (MemoryStream msDencrypt = new MemoryStream(byteToDecrypt))
            {
                //считать IV
                var IV = new byte[byteBlockSize];
                msDencrypt.Read(IV, 0, IV.Length);
                var des = CreateDes(symmetricKey, IV);
                ICryptoTransform decryptor = des.CreateDecryptor(des.Key, des.IV);
                byte[] data = new byte[msDencrypt.Length - des.IV.Length];
                using (CryptoStream csDencrypted = new CryptoStream(msDencrypt, decryptor,
                    CryptoStreamMode.Read))
                {
                    int bytesReadCount = csDencrypted.Read(data, 0, data.Length);
                    byte[] result = new byte[bytesReadCount];
                    Array.Copy(data, result, result.Length);
                    return result;
                }
            }
        }
        /// <summary>
        /// Зашифровать ключ
        /// </summary>
        /// <param name="RSAXmlString">Публичные параметры RSA</param>
        /// <param name="key">Ключ</param>
        /// <returns></returns>
        public static byte[] EncryptKey(string RSAXmlString, byte[] key)
        {
            RSACryptoServiceProvider RSA = new RSACryptoServiceProvider(RSAKeySize);
            RSA.FromXmlString(RSAXmlString);
            return RSA.Encrypt(key, false);
        }
        /// <summary>
        /// Расшифровать ключ
        /// </summary>
        /// <param name="RSAXmlString">Приватные параметры RSA</param>
        /// <param name="key">Зашифрованный ключ</param>
        /// <returns></returns>
        public static byte[] DecryptKey(string RSAXmlString, byte[] key)
        {
            RSACryptoServiceProvider RSA = new RSACryptoServiceProvider(RSAKeySize);
            RSA.FromXmlString(RSAXmlString);
            return RSA.Decrypt(key, false);
        }
        /// <summary>
        /// Подпись приватным ключом
        /// </summary>
        /// <param name="RSAXmlString">Приватные параметры</param>
        /// <param name="hash">Хеш данных</param>
        /// <returns></returns>
        public static byte[] SignHash(string RSAXmlString, byte[] hash)
        {
            RSACryptoServiceProvider RSAalg = new RSACryptoServiceProvider(2048);
            RSAalg.FromXmlString(RSAXmlString);
            return RSAalg.SignHash(hash, "SHA512");
        }
        /// <summary>
        /// Проверка подписи
        /// </summary>
        /// <param name="RSAXmlString">Публичные параметры</param>
        /// <param name="hash">Хеш данных</param>
        /// <param name="signature">Подпись</param>
        /// <returns></returns>
        public static bool VerifyHash(string RSAXmlString, byte[] hash, byte[] signature)
        {
            RSACryptoServiceProvider RSAalg = new RSACryptoServiceProvider(2048);
            RSAalg.FromXmlString(RSAXmlString);
            return RSAalg.VerifyHash(hash, "SHA512", signature);
        }
    }
}
