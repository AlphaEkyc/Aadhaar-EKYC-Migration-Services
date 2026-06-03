using Aadhaar.EKYC.Infrastructure.Crypto;
using Aadhaar.EKYC.Infrastructure.Options;
using Microsoft.Extensions.Options;
using System;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Aadhaar.EKYC.Infrastructure.Cryptography
{
    public sealed class PfxRsaKeyDecryptor : IRsaKeyDecryptor
    {
        private readonly UidaiOptions _options;

        // ✅ FIX: use IOptions
        public PfxRsaKeyDecryptor(IOptions<UidaiOptions> options)
        {
            _options = options?.Value
                ?? throw new ArgumentNullException(nameof(options));
        }

        public byte[] DecryptSecretKey(
            byte[] encryptedSecretKey,
            byte[] padding,
            byte[] keyIdentifier)
        {
            if (encryptedSecretKey == null || encryptedSecretKey.Length == 0)
                throw new ArgumentException("Encrypted secret key missing");

            // ✅ FIX: use correct property names from appsettings
            using X509Certificate2 cert = new X509Certificate2(
                _options.SigninCertificatePath,
                _options.SigninCertificatepwd,
                X509KeyStorageFlags.MachineKeySet |
                X509KeyStorageFlags.PersistKeySet |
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