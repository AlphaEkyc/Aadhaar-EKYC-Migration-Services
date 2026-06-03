using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Aadhaar.EKYC.Infrastructure.Crypto
{
    public sealed class AesCbcDecryptor : IAesDecryptor
    {
        public byte[] Decrypt(byte[] encryptedData, byte[] key, byte[] iv)
        {
            using Aes aes = Aes.Create();
            aes.KeySize = 256;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.Key = key;
            aes.IV = iv;

            using ICryptoTransform decryptor = aes.CreateDecryptor();
            return decryptor.TransformFinalBlock(encryptedData, 0, encryptedData.Length);
        }
    }
}
