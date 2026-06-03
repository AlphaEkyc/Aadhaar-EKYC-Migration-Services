using System.Security.Cryptography;

namespace Aadhaar.EKYC.Infrastructure.Crypto
{
    public class AesGcmEncryptor
    {
        public static byte[] Encrypt(byte[] plainBytes, byte[] key, out byte[] nonce, out byte[] tag)
        {
            nonce = RandomNumberGenerator.GetBytes(12); // GCM standard
            tag = new byte[16]; // Authentication tag

            byte[] cipherBytes = new byte[plainBytes.Length];

            using (var aesGcm = new AesGcm(key))
            {
                aesGcm.Encrypt(nonce, plainBytes, cipherBytes, tag);
            }

            return cipherBytes;
        }
    }
}