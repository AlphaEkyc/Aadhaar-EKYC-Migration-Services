using Aadhaar.EKYC.Infrastructure.Crypto;
using Aadhaar.EKYC.Infrastructure.Crypto.Helper;
using Aadhaar.EKYC.Infrastructure.Crypto.Interface;
using System.Security.Cryptography;
using System.Text;

public class UidaiPayLoadDecryptor : IUidaiPayloadVerifier
{
    private readonly IAesDecryptor _aesDecryptor;
    private readonly IRsaKeyDecryptor _rsaDecryptor;

    public UidaiPayLoadDecryptor(IAesDecryptor aesDecryptor, IRsaKeyDecryptor rsaDecryptor)
    {
        _aesDecryptor = aesDecryptor;
        _rsaDecryptor = rsaDecryptor;
    }

    public byte[] Process(byte[] encryptedData)
    {
        if (encryptedData == null || encryptedData.Length == 0)
            throw new ArgumentException("Encrypted data is empty");

        byte[][] versionSplit = ByteSplitter.Split(encryptedData, 11);
        byte[] payload =
            Encoding.ASCII.GetString(versionSplit[0]) == "VERSION_1.0"
                ? versionSplit[1]
                : encryptedData;

        byte[][] keySplit = ByteSplitter.Split(payload, 294);
        byte[] publicKeyBlock = keySplit[0];
        byte[] remaining = keySplit[1];

        byte[][] ivSplit = ByteSplitter.Split(remaining, 32);
        byte[] iv = ivSplit[0];
        byte[] afterIv = ivSplit[1];

        byte[][] secretSplit = ByteSplitter.Split(afterIv, 256);
        byte[] encryptedAesKey = secretSplit[0];
        byte[] encryptedPayload = secretSplit[1];

        byte[] aesKey = _rsaDecryptor.DecryptSecretKey(
            encryptedAesKey,
            iv,
            PublicKeyExtractor.GetPublicKeyInfo(publicKeyBlock)
        );

        return _aesDecryptor.Decrypt(encryptedPayload, aesKey, iv);
    }

    public byte[] VerifyAndExtractPayLoad(byte[] decryptedData)
    {
        if (decryptedData == null || decryptedData.Length <= 32)
            throw new InvalidOperationException("Invalid UIDAI decrypted payload");

        byte[] hashFromPayload = new byte[32];
        Buffer.BlockCopy(decryptedData, 0, hashFromPayload, 0, 32);

        byte[] actualData = new byte[decryptedData.Length - 32];
        Buffer.BlockCopy(decryptedData, 32, actualData, 0, actualData.Length);

        using SHA256 sha = SHA256.Create();
        byte[] computedHash = sha.ComputeHash(actualData);

        if (!CryptographicOperations.FixedTimeEquals(hashFromPayload, computedHash))
            throw new CryptographicException("UIDAI payload hash mismatch");

        return actualData;
    }
}