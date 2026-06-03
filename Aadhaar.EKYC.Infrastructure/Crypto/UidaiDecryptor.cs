using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Encodings;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Aadhaar.EKYC.Infrastructure.Crypto
{
    public class UidaiDecryptor
    {
        private readonly string _pfxPath;
        private readonly string _password;

        public UidaiDecryptor(string pfxPath, string password)
        {
            _pfxPath = pfxPath;
            _password = password;

        }

        public byte[] Decrypt(byte[] data)  
        {
            if (data == null || data.Length == 0)
                throw new Exception("Invalid UIDAI response data");

            // VERSION HEADER CHECK
            byte[][] verDataSplit = Split(data, 11);
            string version = Encoding.ASCII.GetString(verDataSplit[0]);

            byte[] verData = version == "VERSION_1.0" ? verDataSplit[1] : data;

            // PUBLIC KEY + MERGED DATA
            byte[][] dataParts = Split(verData, 294);

            byte[] publicKey = dataParts[0];
            byte[] publicKeyModulus = GetPublicKeyInfo(publicKey);

            byte[] mergedData = dataParts[1];

            // PADDING + REMAINING DATA
            byte[][] padSplit = Split(mergedData, 32);

            byte[] padding = padSplit[0];
            byte[] remaining = padSplit[1];

            // ENCRYPTED AES KEY + ENCRYPTED MESSAGE
            byte[][] keySplit = Split(remaining, 256);

            byte[] encryptedSecret = keySplit[0];
            byte[] encryptedMessage = keySplit[1];

            // DECRYPT AES KEY
            byte[] secretKey = DecryptAESKey(encryptedSecret, padding, publicKeyModulus);
            Console.WriteLine("secretKey", secretKey);

            // DECRYPT MESSAGE
            byte[] plainText = DecryptMessage(encryptedMessage, padding, secretKey);

            // HASH + XML
            byte[][] result = Split(plainText, 32);

            byte[] expectedHash = result[0];
            byte[] xmlData = result[1];

            byte[] calculatedHash = GenerateHash(xmlData);

            if (!CompareHash(calculatedHash, expectedHash))
                throw new Exception("File is Corrupt or invalid!");

            return xmlData;
        }

        private byte[] DecryptAESKey(byte[] encryptedKey, byte[] pad, byte[] modulus)
        {
            AsymmetricKeyParameter privateKey = GetPrivateKey(_pfxPath, _password);

            IAsymmetricBlockCipher cipher =
                new OaepEncoding(new RsaEngine(), new Sha256Digest(), pad);

            cipher.Init(false, privateKey);

            return cipher.ProcessBlock(encryptedKey, 0, encryptedKey.Length);
        }



        private byte[] DecryptMessage(byte[] encryptedMessage, byte[] padding, byte[] key)
        {
            byte[] iv = new byte[16];
            Array.Copy(padding, 0, iv, 0, 16);

            KeyParameter aesKey = ParameterUtilities.CreateKeyParameter("AES", key);
            ParametersWithIV aesIV = new ParametersWithIV(aesKey, iv);

            IBufferedCipher cipher = CipherUtilities.GetCipher("AES/CFB/NoPadding");

            cipher.Init(false, aesIV);

            return cipher.DoFinal(encryptedMessage);
        }

        //private AsymmetricKeyParameter GetPrivateKey()
        //{
        //    X509Certificate2 cert = new X509Certificate2(
        //        _pfxPath,
        //        _password,
        //        X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet
        //    );

        //    RSA rsa = cert.GetRSAPrivateKey();

        //    if (rsa == null)
        //        throw new Exception("Private key not found in certificate");

        //    return DotNetUtilities.GetRsaKeyPair(rsa).Private;
        //}

        private AsymmetricKeyParameter GetPrivateKey(string fileName, string password)
        {
            X509Certificate2 cert = new X509Certificate2(
                fileName,
                password,
                X509KeyStorageFlags.Exportable |
                X509KeyStorageFlags.PersistKeySet |
                X509KeyStorageFlags.UserKeySet
            );

            if (!cert.HasPrivateKey)
                throw new Exception("Certificate does not contain a private key");

            RSA rsa = cert.GetRSAPrivateKey();

            if (rsa == null)
                throw new Exception("Unable to extract RSA private key");

            return DotNetUtilities.GetRsaKeyPair(rsa).Private;
        }
        private byte[] GetPublicKeyInfo(byte[] pubkey)
        {
            RsaKeyParameters rsaKeyParam =
                (RsaKeyParameters)PublicKeyFactory.CreateKey(pubkey);

            return rsaKeyParam.Modulus.ToByteArrayUnsigned();
        }

        private byte[] GenerateHash(byte[] message)
        {
            using SHA256 sha = SHA256.Create();
            return sha.ComputeHash(message);
        }

        private bool CompareHash(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
                return false;

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                    return false;
            }

            return true;
        }

        public static byte[][] Split(byte[] source, int firstLength)
        {
            byte[] first = new byte[firstLength];
            byte[] second = new byte[source.Length - firstLength];

            Buffer.BlockCopy(source, 0, first, 0, firstLength);
            Buffer.BlockCopy(source, firstLength, second, 0, second.Length);

            return new byte[][] { first, second };
        }
    }
}