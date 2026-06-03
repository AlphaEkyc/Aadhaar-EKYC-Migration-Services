using Aadhaar.EKYC.Infrastructure.Crypto;
using Aadhaar.EKYC.Infrastructure.Options;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Aadhaar.EKYC.Infrastructure.Cryptography
{
    public sealed class PfxRsaKeyDecryptor : IRsaKeyDecryptor
    {
        private readonly UidaiOptions _options;


        public PfxRsaKeyDecryptor(UidaiOptions options)
        {
            _options = options
             ?? throw new ArgumentNullException(nameof(options));

        }

        public byte[] DecryptSecretKey(
            byte[] encryptedSecretKey,
            byte[] padding,
            byte[] keyIdentifier)
        {
            if (encryptedSecretKey == null || encryptedSecretKey.Length == 0)
                throw new ArgumentException("Encrypted secret key missing");

            using X509Certificate2 cert = new X509Certificate2(
                 _options.PfxPath,
            _options.PfxPassword,
                X509KeyStorageFlags.MachineKeySet |
                X509KeyStorageFlags.Exportable
            );

            using RSA rsa = cert.GetRSAPrivateKey()
                ?? throw new CryptographicException("Private key not found in PFX");

            return rsa.Decrypt(
                encryptedSecretKey,
                RSAEncryptionPadding.OaepSHA256
            );
        }
    }
}
