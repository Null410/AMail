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
        public static bool CompareByteArray(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i]) return false;
            }
            return true;
        }
        public static byte[] GetSHA512(string value)
        {
            var sha512 = SHA512.Create();
            return sha512.ComputeHash(Encoding.Default.GetBytes(value));
        }
        public static bool CompareSHA512(byte[] hash, string value)
        {
            var sha512 = SHA512.Create();
            return CompareByteArray(hash, 
                sha512.ComputeHash(Encoding.Default.GetBytes(value));
        }
    }
}
