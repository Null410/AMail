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
        public static void SaveRandomRSAKeys(string publicKeyPath, string privateKeyPath)
        {
            var RSA = new RSACryptoServiceProvider(2048);
            File.WriteAllText(publicKeyPath, RSA.ToXmlString(false));
            File.WriteAllText(privateKeyPath, RSA.ToXmlString(true));
        }
    }
}
