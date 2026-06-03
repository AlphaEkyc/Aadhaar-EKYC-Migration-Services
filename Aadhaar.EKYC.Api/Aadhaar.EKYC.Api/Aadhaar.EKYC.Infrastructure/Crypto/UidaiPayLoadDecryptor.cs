using Aadhaar.EKYC.Infrastructure.Crypto.Helper;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Aadhaar.EKYC.Infrastructure.Crypto.Interface
{
    public class UidaiPayLoadDecryptor : IUidaiPayloadVerifier
    {
        private readonly IAesDecryptor _aesDecryptor;
        private readonly IRsaKeyDecryptor _Decryptor;

        public UidaiPayLoadDecryptor(IAesDecryptor aesDecryptor, IRsaKeyDecryptor decryptor)
        {
            _aesDecryptor = aesDecryptor;
            _Decryptor = decryptor;
        }
        public byte[] Process(byte[] encryptedData)
        {
            // VERSION
            byte[][] versionSplit = ByteSplitter.Split(encryptedData, 11);
            byte[] payload =
                Encoding.ASCII.GetString(versionSplit[0]) == "VERSION_1.0"
                    ? versionSplit[1]
                    : encryptedData;
            // PUBLIC KEY
            byte[][] keySplit = ByteSplitter.Split(payload, 294);
            byte[] publicKeyBlock = keySplit[0];
            byte[] remaining = keySplit[1];

            // IV
            byte[][] ivSplit = ByteSplitter.Split(remaining, 32);
            byte[] iv = ivSplit[0];
            byte[] afterIv = ivSplit[1];

            // SECRET KEY + PAYLOAD
            byte[][] secretSplit = ByteSplitter.Split(afterIv, 256);
            byte[] encryptedAesKey = secretSplit[0];
            byte[] encryptedPayload = secretSplit[1];

            // RSA DECRYPT AES KEY
            byte[] aesKey = _Decryptor.DecryptSecretKey(
                encryptedAesKey,
                iv,
                PublicKeyExtractor.GetPublicKeyInfo(publicKeyBlock)
            );

            // AES DECRYPT PAYLOAD
            return _aesDecryptor.Decrypt(encryptedPayload, aesKey, iv);
        }

        public byte[] VerifyAndExtractPayLoad(byte[] decryptedData)
        {
            if (decryptedData == null || decryptedData.Length <= 32)
                throw new InvalidOperationException("Invalid UIDAI decrypted payload");

            // 1. HASH (first 32 bytes)
            byte[] hashFromPayload = new byte[32];
            Buffer.BlockCopy(decryptedData, 0, hashFromPayload, 0, 32);

            // 2. ACTUAL DATA
            byte[] actualData = new byte[decryptedData.Length - 32];
            Buffer.BlockCopy(decryptedData, 32, actualData, 0, actualData.Length);

            // 3. COMPUTE HASH
            using SHA256 sha = SHA256.Create();
            byte[] computedHash = sha.ComputeHash(actualData);

            // 4. VERIFY
            if (!CryptographicOperations.FixedTimeEquals(hashFromPayload, computedHash))
                throw new CryptographicException("UIDAI payload hash mismatch");

            // 5. RETURN VERIFIED PAYLOAD
            return actualData;
        }
    }

}






