using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Aadhaar.EKYC.Infrastructure.Crypto
{
    public class RsaEncryptor
    {
        public static byte[] Encrypt(byte[] data, string certPath)
        {
            // ... existing checks ...
            var cert = new X509Certificate2(certPath);

            using RSA rsa = cert.GetRSAPublicKey()
                ?? throw new Exception("RSA PUBLIC KEY NOT FOUND");

            // Standard for Aadhaar Session Key encryption
            return rsa.Encrypt(data, RSAEncryptionPadding.Pkcs1);
        }
    }
}