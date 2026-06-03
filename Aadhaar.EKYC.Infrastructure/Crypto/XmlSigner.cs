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
    public class XmlSigner : IXmlSigner
    {
        private readonly UidaiOptions _options;

        public XmlSigner(IOptions<UidaiOptions> options)
        {
            _options = options.Value;
        }

        //public string SignXmlUsingPfx(XDocument xml)
        //{
        //    if (xml == null) throw new ArgumentNullException(nameof(xml));

        //    // Disable formatting to keep it minified from the start
        //    string xmlString = xml.ToString(SaveOptions.DisableFormatting);

        //    XmlDocument xmlDoc = new XmlDocument { PreserveWhitespace = true };
        //    xmlDoc.LoadXml(xmlString);

        //    // Load Certificate
        //    //using var cert = new X509Certificate2(
        //    //    _options.SigninCertificatePath,
        //    //    _options.SigninCertificatepwd,
        //    //    X509KeyStorageFlags.EphemeralKeySet
        //    //);
        //    var certPath = Path.Combine(
        //          Directory.GetCurrentDirectory(),
        //            _options.SigninCertificatePath);

        //              Console.WriteLine("Certificate Path: " + certPath);
        //              Console.WriteLine("File Exists: " + File.Exists(certPath));

        //    using var cert = new X509Certificate2(
        //         certPath,
        //            _options.SigninCertificatepwd,
        //            X509KeyStorageFlags.EphemeralKeySet
        //     );

        //    // Setup SignedXml
        //    SignedXml signedXml = new SignedXml(xmlDoc)
        //    {
        //        SigningKey = cert.GetRSAPrivateKey()
        //    };

        //    // Standard UIDAI Algorithms
        //    signedXml.SignedInfo.SignatureMethod = "http://www.w3.org/2001/04/xmldsig-more#rsa-sha256";
        //    signedXml.SignedInfo.CanonicalizationMethod = SignedXml.XmlDsigExcC14NTransformUrl;

        //    // Configure Reference
        //    Reference reference = new Reference { Uri = "" }; // Sign entire doc
        //    reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
        //    reference.AddTransform(new XmlDsigExcC14NTransform());
        //    reference.DigestMethod = "http://www.w3.org/2001/04/xmlenc#sha256";
        //    signedXml.AddReference(reference);

        //    // Add KeyInfo
        //    KeyInfo keyInfo = new KeyInfo();
        //    keyInfo.AddClause(new KeyInfoX509Data(cert));
        //    signedXml.KeyInfo = keyInfo;

        //    // Compute
        //    signedXml.ComputeSignature();

        //    // IMPORTANT: Just import and append. No manual xmlns setting.
        //    XmlElement xmlDigitalSignature = signedXml.GetXml();
        //    xmlDoc.DocumentElement!.AppendChild(xmlDoc.ImportNode(xmlDigitalSignature, true));

        //    // Final Output: Ensure NO XML Declaration and NO Newlines
        //    return xmlDoc.DocumentElement.OuterXml;
        //}

        public string SignXmlUsingPfx(XDocument xml)
        {
            if (xml == null)
                throw new ArgumentNullException(nameof(xml));

            Console.WriteLine("===== BUILD SIGN V2 =====");

            // Keep XML compact
            string xmlString =
                xml.ToString(SaveOptions.DisableFormatting);

            XmlDocument xmlDoc = new XmlDocument
            {
                PreserveWhitespace = true
            };

            xmlDoc.LoadXml(xmlString);

            // IMPORTANT:
            // appsettings now already contains FULL Linux path
            string certPath =
                _options.SigninCertificatePath;

            Console.WriteLine("Certificate Path: " + certPath);

            bool fileExists = File.Exists(certPath);

            Console.WriteLine("File Exists: " + fileExists);

            if (!fileExists)
                throw new Exception(
                    "Certificate file not found");

            // IMPORTANT CHANGE:
            // MachineKeySet instead of EphemeralKeySet
            using var cert = new X509Certificate2(
                certPath,
                _options.SigninCertificatepwd,
                X509KeyStorageFlags.MachineKeySet
            );

            Console.WriteLine(
                "Certificate Subject: " + cert.Subject);

            Console.WriteLine(
                "Has Private Key: " + cert.HasPrivateKey);

            if (!cert.HasPrivateKey)
                throw new Exception(
                    "Certificate private key missing");

            // IMPORTANT:
            // validate RSA key explicitly
            RSA? rsaKey = cert.GetRSAPrivateKey();

            if (rsaKey == null)
                throw new Exception(
                    "RSA private key is null");

            // Setup SignedXml
            SignedXml signedXml =
                new SignedXml(xmlDoc);

            signedXml.SigningKey = rsaKey;

            // UIDAI SHA256 configuration
            signedXml.SignedInfo.SignatureMethod =
                SignedXml.XmlDsigRSASHA256Url;

            signedXml.SignedInfo.CanonicalizationMethod =
                SignedXml.XmlDsigExcC14NTransformUrl;

            // Reference
            Reference reference = new Reference
            {
                Uri = ""
            };

            reference.AddTransform(
                new XmlDsigEnvelopedSignatureTransform());

            reference.AddTransform(
                new XmlDsigExcC14NTransform());

            reference.DigestMethod =
                SignedXml.XmlDsigSHA256Url;

            signedXml.AddReference(reference);

            // KeyInfo
            KeyInfo keyInfo = new KeyInfo();

            KeyInfoX509Data x509Data =
                new KeyInfoX509Data(cert);

            x509Data.AddCertificate(cert);

            keyInfo.AddClause(x509Data);

            signedXml.KeyInfo = keyInfo;

            // Compute Signature
            signedXml.ComputeSignature();

            XmlElement xmlDigitalSignature =
                signedXml.GetXml();

            xmlDoc.DocumentElement!.AppendChild(
                xmlDoc.ImportNode(
                    xmlDigitalSignature,
                    true));

            Console.WriteLine(
                "XML Signature Generated Successfully");

            return xmlDoc.DocumentElement.OuterXml;
        }
        public string SignXml_HSM(string xml)
        {
            throw new NotImplementedException("HSM not implemented");
        }


        


        public string SignXml_HSM(XDocument xml)
        {
            throw new NotImplementedException("HSM not implemented");
        }
    }
}