using Aadhaar.EKYC.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

public class HybridEncryptionService : IEncryptionService
{
    private readonly string _certPath;
    private readonly string _certPassword;

    public HybridEncryptionService(IConfiguration config)
    {
        _certPath = config["UIDAI:EncCertificatePath"];
        _certPassword = config["UIDAI:EncCertificatePass"];
    }

    // ================= 🔐 HYBRID ENCRYPT =================
    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return "";

        // 1️⃣ Generate AES session key
        byte[] sessionKey = new byte[32];
        RandomNumberGenerator.Fill(sessionKey);

        // 2️⃣ AES Encrypt data
        using Aes aes = Aes.Create();
        aes.Key = sessionKey;
        aes.GenerateIV();

        byte[] encryptedData;
        using (var ms = new MemoryStream())
        {
            ms.Write(aes.IV, 0, aes.IV.Length);

            using var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);
            using var sw = new StreamWriter(cs);

            sw.Write(plainText);

            encryptedData = ms.ToArray();
        }

        // 3️⃣ Encrypt AES key using YOUR certificate (RSA)
        X509Certificate2 cert;

        if (_certPath.EndsWith(".pfx", StringComparison.OrdinalIgnoreCase))
            cert = new X509Certificate2(_certPath, _certPassword);
        else
            cert = new X509Certificate2(_certPath);

        using RSA rsa = cert.GetRSAPublicKey();

        byte[] encryptedKey = rsa.Encrypt(sessionKey, RSAEncryptionPadding.Pkcs1);

        // 4️⃣ Combine everything
        // Format: [keyLength][encryptedKey][data]
        byte[] keyLength = BitConverter.GetBytes(encryptedKey.Length);

        byte[] finalBytes = keyLength
            .Concat(encryptedKey)
            .Concat(encryptedData)
            .ToArray();

        return Convert.ToBase64String(finalBytes);
    }

    // ================= 🔓 HYBRID DECRYPT =================
    public string Decrypt(string encryptedText)
    {
        if (string.IsNullOrEmpty(encryptedText))
            return "";

        if (!_certPath.EndsWith(".pfx", StringComparison.OrdinalIgnoreCase))
            throw new Exception("Decryption requires .pfx certificate");

        byte[] fullData = Convert.FromBase64String(encryptedText);

        // 1️⃣ Read key length
        int keyLength = BitConverter.ToInt32(fullData, 0);

        // 2️⃣ Extract encrypted key
        byte[] encryptedKey = fullData.Skip(4).Take(keyLength).ToArray();

        // 3️⃣ Extract encrypted data
        byte[] encryptedData = fullData.Skip(4 + keyLength).ToArray();

        // 4️⃣ Decrypt AES key using RSA
        X509Certificate2 cert = new X509Certificate2(_certPath, _certPassword);
        using RSA rsa = cert.GetRSAPrivateKey();

        byte[] sessionKey = rsa.Decrypt(encryptedKey, RSAEncryptionPadding.Pkcs1);

        // 5️⃣ AES Decrypt
        using Aes aes = Aes.Create();
        aes.Key = sessionKey;

        byte[] iv = new byte[16];
        Array.Copy(encryptedData, iv, iv.Length);

        using var cs = new CryptoStream(
            new MemoryStream(encryptedData, 16, encryptedData.Length - 16),
            aes.CreateDecryptor(aes.Key, iv),
            CryptoStreamMode.Read);

        using var sr = new StreamReader(cs);

        return sr.ReadToEnd();
    }
}