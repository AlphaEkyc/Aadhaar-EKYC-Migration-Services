//using Aadhaar.EKYC.Infrastructure.Options;
//using Microsoft.Extensions.Options;
//using Org.BouncyCastle.Crypto;
//using Org.BouncyCastle.Crypto.Digests;
//using Org.BouncyCastle.Crypto.Encodings;
//using Org.BouncyCastle.Crypto.Engines;
//using Org.BouncyCastle.Crypto.Parameters;
//using Org.BouncyCastle.Math;
//using Org.BouncyCastle.OpenSsl;
//using Org.BouncyCastle.Security;
//using System;
//using System.Collections.Generic;
//using System.Security.Cryptography;
//using System.Security.Cryptography.X509Certificates;
//using System.Security.Cryptography.Xml;
//using System.Text;
//using System.Xml;
//using System.Xml.Linq;

//namespace Aadhaar.EKYC.Infrastructure.Crypto
//{
//    public class Encryption : IXmlSigner
//    {
//        private readonly UidaiOptions _Options;

//        public Encryption(IOptions<UidaiOptions> options)
//        {

//            _Options = options.Value;
//        }

//        public string SignXml_HSM(string xml)
//        {
//            return xml;
//        }
//        public string SignXmlUsingPfx(XDocument inputXml)
//        {
//            string? signincertificatepath = _Options.SigninCertificatePath;
//            string? signinpwd = _Options.SigninCertificatepwd;

//            X509Certificate2 uidcert = new X509Certificate2(
//    signincertificatepath,
//    signinpwd,
//    X509KeyStorageFlags.MachineKeySet |
//    X509KeyStorageFlags.PersistKeySet |
//    X509KeyStorageFlags.Exportable
//);

//            Console.WriteLine($"Cert Validity: {uidcert.NotBefore} → {uidcert.NotAfter}");


//            var xmlDoc = new XmlDocument();
//            xmlDoc.LoadXml(inputXml.ToString(SaveOptions.None));
//            RSA provider = uidcert.GetRSAPrivateKey();


//            if (xmlDoc == null)
//                throw new ArgumentException("xmldoc");
//            if (provider == null)
//                throw new ArgumentException("provider");

//            // Create a SignedXml object.
//            SignedXml signedXml = new SignedXml(xmlDoc);

//            // Add the key to the SignedXml document.
//            signedXml.SigningKey = provider;

//            // Create a reference to be signed.
//            Reference reference = new Reference();
//            reference.Uri = "";

//            // Add an enveloped transformation to the reference.
//            XmlDsigEnvelopedSignatureTransform env = new XmlDsigEnvelopedSignatureTransform();
//            reference.AddTransform(env);

//            // Add the reference to the SignedXml object.
//            signedXml.AddReference(reference);

//            // Add an RSAKeyValue KeyInfo (optional; helps recipient find key to validate).
//            KeyInfo keyInfo = new KeyInfo();

//            KeyInfoX509Data clause = new KeyInfoX509Data();
//            clause.AddSubjectName(uidcert.Subject);
//            clause.AddCertificate(uidcert);
//            keyInfo.AddClause(clause);
//            signedXml.KeyInfo = keyInfo;

//            // Compute the signature.
//            signedXml.ComputeSignature();
//            XmlElement xmlDigitalSignature = signedXml.GetXml();
//            xmlDoc.DocumentElement.AppendChild(xmlDoc.ImportNode(xmlDigitalSignature, true));
//            return xmlDoc.InnerXml;

//        }

//    }
//}

using Aadhaar.EKYC.Infrastructure.Crypto.Interface;
using Aadhaar.EKYC.Infrastructure.Options;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;
using System.Xml.Linq;

namespace Aadhaar.EKYC.Infrastructure.Crypto
{
    public class Encryption : IXmlSigner
    {
        private readonly UidaiOptions _Options;

        public Encryption(IOptions<UidaiOptions> options)
        {
            _Options = options.Value;
        }

        public string SignXml_HSM(string xml)
        {
            // HSM signing not implemented yet
            return xml;
        }
        //public string SignXmlUsingPfx(string inputXml)
        //{
        //    // SAFETY 1 — validate input
        //    if (string.IsNullOrWhiteSpace(inputXml))
        //        throw new ArgumentNullException(nameof(inputXml));

        //    string? certPathConfig = _Options.SigninCertificatePath;
        //    string? certPwd = _Options.SigninCertificatepwd;

        //    // SAFETY 2 — config validation
        //    if (string.IsNullOrWhiteSpace(certPathConfig))
        //        throw new Exception("SigninCertificatePath missing in config");

        //    if (string.IsNullOrWhiteSpace(certPwd))
        //        throw new Exception("SigninCertificatepwd missing in config");

        //    // SAFETY 3 — resolve runtime full path
        //    string fullPath = Path.Combine(
        //        AppContext.BaseDirectory,
        //        certPathConfig);

        //    Console.WriteLine("PFX Full Path: " + fullPath);

        //    // SAFETY 4 — file exists
        //    if (!File.Exists(fullPath))
        //        throw new Exception($"PFX file not found: {fullPath}");

        //    // SAFETY 5 — load certificate
        //    var cert = new X509Certificate2(
        //        fullPath,
        //        certPwd,
        //        X509KeyStorageFlags.EphemeralKeySet |
        //        X509KeyStorageFlags.Exportable
        //    );

        //    if (!cert.HasPrivateKey)
        //        throw new Exception("Certificate loaded but private key missing");

        //    Console.WriteLine($"Cert Valid: {cert.NotBefore} → {cert.NotAfter}");

        //    // Load XML from STRING
        //    var xmlDoc = new XmlDocument
        //    {
        //        PreserveWhitespace = true
        //    };

        //    xmlDoc.LoadXml(inputXml);

        //    // SAFETY 6 — RSA key access
        //    RSA? rsaKey = cert.GetRSAPrivateKey();
        //    if (rsaKey == null)
        //        throw new Exception("RSA private key not accessible");

        //    // XML SIGNING
        //    var signedXml = new SignedXml(xmlDoc);
        //    signedXml.SigningKey = rsaKey;

        //    var reference = new Reference();
        //    reference.Uri = "";

        //    var envTransform = new XmlDsigEnvelopedSignatureTransform();
        //    reference.AddTransform(envTransform);

        //    signedXml.AddReference(reference);

        //    // Include certificate in signature
        //    var keyInfo = new KeyInfo();
        //    var x509Data = new KeyInfoX509Data(cert);
        //    x509Data.AddSubjectName(cert.Subject);
        //    keyInfo.AddClause(x509Data);
        //    signedXml.KeyInfo = keyInfo;

        //    // Compute signature
        //    signedXml.ComputeSignature();

        //    XmlElement signature = signedXml.GetXml();

        //    xmlDoc.DocumentElement!.AppendChild(
        //        xmlDoc.ImportNode(signature, true));

        //    return xmlDoc.InnerXml;
        //}
        //public string SignXmlUsingPfx(XDocument inputXml)
        //{
        //    // ✅ SAFETY 1 — validate input
        //    if (inputXml == null)
        //        throw new ArgumentNullException(nameof(inputXml));

        //    string? certPathConfig = _Options.SigninCertificatePath;
        //    string? certPwd = _Options.SigninCertificatepwd;

        //    // ✅ SAFETY 2 — config validation
        //    if (string.IsNullOrWhiteSpace(certPathConfig))
        //        throw new Exception("SigninCertificatePath missing in config");

        //    if (string.IsNullOrWhiteSpace(certPwd))
        //        throw new Exception("SigninCertificatepwd missing in config");

        //    // ✅ SAFETY 3 — resolve runtime full path
        //    string fullPath = Path.Combine(
        //        AppContext.BaseDirectory,
        //        certPathConfig);

        //    Console.WriteLine("PFX Full Path: " + fullPath);

        //    // ✅ SAFETY 4 — file exists
        //    if (!File.Exists(fullPath))
        //        throw new Exception($"PFX file not found: {fullPath}");

        //    // ✅ SAFETY 5 — load certificate (best compatibility flags)
        //    var cert = new X509Certificate2(
        //        fullPath,
        //        certPwd,
        //        X509KeyStorageFlags.EphemeralKeySet |
        //        X509KeyStorageFlags.Exportable
        //    );

        //    // ✅ SAFETY 6 — must have private key
        //    if (!cert.HasPrivateKey)
        //        throw new Exception("Certificate loaded but private key missing");

        //    Console.WriteLine(
        //        $"Cert Valid: {cert.NotBefore} → {cert.NotAfter}");

        //    // Load XML
        //    var xmlDoc = new XmlDocument
        //    {
        //        PreserveWhitespace = true
        //    };
        //    xmlDoc.LoadXml(inputXml.ToString(SaveOptions.None));

        //    // ✅ SAFETY 7 — RSA key access
        //    RSA? rsaKey = cert.GetRSAPrivateKey();
        //    if (rsaKey == null)
        //        throw new Exception("RSA private key not accessible");

        //    // ===== XML SIGNING =====

        //    var signedXml = new SignedXml(xmlDoc);
        //    signedXml.SigningKey = rsaKey;

        //    var reference = new Reference();
        //    reference.Uri = "";

        //    var envTransform =
        //        new XmlDsigEnvelopedSignatureTransform();
        //    reference.AddTransform(envTransform);

        //    signedXml.AddReference(reference);

        //    // Key info (include cert)
        //    var keyInfo = new KeyInfo();
        //    var x509Data = new KeyInfoX509Data(cert);
        //    x509Data.AddSubjectName(cert.Subject);
        //    keyInfo.AddClause(x509Data);
        //    signedXml.KeyInfo = keyInfo;

        //    // Compute signature
        //    signedXml.ComputeSignature();

        //    XmlElement signature =
        //        signedXml.GetXml();

        //    xmlDoc.DocumentElement!.AppendChild(
        //        xmlDoc.ImportNode(signature, true));

        //    return xmlDoc.InnerXml;
        //}

        public string SignXmlUsingPfx(XDocument inputXml)
        {
            // ✅ SAFETY 1 — validate input
            if (inputXml == null)
                throw new ArgumentNullException(nameof(inputXml));

            string? certPathConfig = _Options.SigninCertificatePath;
            string? certPwd = _Options.SigninCertificatepwd;

            // ✅ SAFETY 2 — config validation
            if (string.IsNullOrWhiteSpace(certPathConfig))
                throw new Exception("SigninCertificatePath missing in config");

            if (string.IsNullOrWhiteSpace(certPwd))
                throw new Exception("SigninCertificatepwd missing in config");

            // ✅ SAFETY 3 — resolve runtime full path
            string fullPath = Path.Combine(
                AppContext.BaseDirectory,
                certPathConfig);

            Console.WriteLine("PFX Full Path: " + fullPath);

            // ✅ SAFETY 4 — file exists
            if (!File.Exists(fullPath))
                throw new Exception($"PFX file not found: {fullPath}");

            // ✅ SAFETY 5 — load certificate (best compatibility flags)
            var cert = new X509Certificate2(
                fullPath,
                certPwd,
                X509KeyStorageFlags.EphemeralKeySet |
                X509KeyStorageFlags.Exportable
            );

            // ✅ SAFETY 6 — must have private key
            if (!cert.HasPrivateKey)
                throw new Exception("Certificate loaded but private key missing");

            Console.WriteLine(
                $"Cert Valid: {cert.NotBefore} → {cert.NotAfter}");

            // Load XML
            var xmlDoc = new XmlDocument
            {
                PreserveWhitespace = true
            };
            xmlDoc.LoadXml(inputXml.ToString(SaveOptions.None));

            // ✅ SAFETY 7 — RSA key access
            RSA? rsaKey = cert.GetRSAPrivateKey();
            if (rsaKey == null)
                throw new Exception("RSA private key not accessible");

            // ===== XML SIGNING =====

            var signedXml = new SignedXml(xmlDoc);
            signedXml.SigningKey = rsaKey;

            var reference = new Reference();
            reference.Uri = "";

            var envTransform =
                new XmlDsigEnvelopedSignatureTransform();
            reference.AddTransform(envTransform);

            signedXml.AddReference(reference);

            // Key info (include cert)
            var keyInfo = new KeyInfo();
            var x509Data = new KeyInfoX509Data(cert);
            x509Data.AddSubjectName(cert.Subject);
            keyInfo.AddClause(x509Data);
            signedXml.KeyInfo = keyInfo;

            // Compute signature
            signedXml.ComputeSignature();

            XmlElement signature =
                signedXml.GetXml();

            xmlDoc.DocumentElement!.AppendChild(
                xmlDoc.ImportNode(signature, true));

            return xmlDoc.InnerXml;
        }

        //public string SignXmlUsingPfx(XDocument inputXml)
        //{
        //    // Validate input
        //    if (inputXml == null)
        //        throw new ArgumentNullException(nameof(inputXml));

        //    string? certPathConfig = _Options.SigninCertificatePath;
        //    string? certPwd = _Options.SigninCertificatepwd;

        //    if (string.IsNullOrWhiteSpace(certPathConfig))
        //        throw new Exception("SigninCertificatePath missing in config");

        //    if (string.IsNullOrWhiteSpace(certPwd))
        //        throw new Exception("SigninCertificatepwd missing in config");

        //    // Resolve full runtime path
        //    string fullPath = Path.Combine(
        //        AppContext.BaseDirectory,
        //        certPathConfig);

        //    Console.WriteLine("===== NEW BUILD 777 =====");
        //    Console.WriteLine("PFX Full Path: " + fullPath);
        //    Console.WriteLine("File Exists: " + File.Exists(fullPath));

        //    // File validation
        //    if (!File.Exists(fullPath))
        //        throw new Exception($"PFX file not found: {fullPath}");

        //    // OLD STABLE STYLE CERTIFICATE LOADING
        //    X509Certificate2 cert = new X509Certificate2(
        //        fullPath,
        //        certPwd,
        //        X509KeyStorageFlags.MachineKeySet
        //    );

        //    if (!cert.HasPrivateKey)
        //        throw new Exception("Certificate loaded but private key missing");

        //    Console.WriteLine(
        //        $"Cert Valid: {cert.NotBefore} -> {cert.NotAfter}");

        //    // Load XML
        //    XmlDocument xmlDoc = new XmlDocument
        //    {
        //        PreserveWhitespace = true
        //    };

        //    xmlDoc.LoadXml(inputXml.ToString(SaveOptions.None));

        //    // OLD STYLE PRIVATE KEY ACCESS
        //    AsymmetricAlgorithm? rsaKey = cert.PrivateKey;

        //    if (rsaKey == null)
        //        throw new Exception("Private key is null");

        //    // SignedXml
        //    SignedXml signedXml = new SignedXml(xmlDoc);

        //    signedXml.SigningKey = rsaKey;

        //    // Reference
        //    Reference reference = new Reference();
        //    reference.Uri = "";

        //    XmlDsigEnvelopedSignatureTransform env =
        //        new XmlDsigEnvelopedSignatureTransform();

        //    reference.AddTransform(env);

        //    signedXml.AddReference(reference);

        //    // KeyInfo
        //    KeyInfo keyInfo = new KeyInfo();

        //    KeyInfoX509Data clause = new KeyInfoX509Data();

        //    clause.AddSubjectName(cert.Subject);
        //    clause.AddCertificate(cert);

        //    keyInfo.AddClause(clause);

        //    signedXml.KeyInfo = keyInfo;

        //    // Compute signature
        //    signedXml.ComputeSignature();

        //    XmlElement xmlDigitalSignature =
        //        signedXml.GetXml();

        //    xmlDoc.DocumentElement!.AppendChild(
        //        xmlDoc.ImportNode(xmlDigitalSignature, true));

        //    return xmlDoc.OuterXml;
        //}







    }
}

