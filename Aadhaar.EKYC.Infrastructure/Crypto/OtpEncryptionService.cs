using System.Security.Cryptography;
using System.Text;

namespace Aadhaar.EKYC.Infrastructure.Crypto
{
    public class OtpEncryptionService
    {
        public string EncryptPid(string pidXml, string ts, byte[] sessionKey)
        {
            byte[] tsBytes = Encoding.UTF8.GetBytes(ts);
            byte[] plainBytes = Encoding.UTF8.GetBytes(pidXml);

            byte[] iv = tsBytes.Skip(7).ToArray();
            byte[] aad = tsBytes.Skip(3).ToArray();

            byte[] cipherBytes = new byte[plainBytes.Length];
            byte[] tag = new byte[16];

            using (var aes = new AesGcm(sessionKey))
            {
                aes.Encrypt(iv, plainBytes, cipherBytes, tag, aad);
            }

            byte[] final = tsBytes.Concat(cipherBytes.Concat(tag)).ToArray();
            return Convert.ToBase64String(final);
        }

        public string GenerateHmac(byte[] pidBytes, byte[] sessionKey, string ts)
        {
            byte[] tsBytes = Encoding.UTF8.GetBytes(ts);

            byte[] iv = tsBytes.Skip(7).ToArray();
            byte[] aad = tsBytes.Skip(3).ToArray();

            byte[] hash = SHA256.HashData(pidBytes);

            byte[] cipher = new byte[hash.Length];
            byte[] tag = new byte[16];

            using (var aes = new AesGcm(sessionKey))
            {
                aes.Encrypt(iv, hash, cipher, tag, aad);
            }

            return Convert.ToBase64String(cipher.Concat(tag).ToArray());
        }
    }
}