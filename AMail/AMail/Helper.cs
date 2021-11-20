using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AMail
{
    static class Helper
    {
        public const string IndoxesDir = "Inboxes";
        public const string SystemFile = "SystemData.dat";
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
