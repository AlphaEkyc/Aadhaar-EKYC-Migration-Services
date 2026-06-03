using Aadhaar.EKYC.Application.DTOs.OTP;
using Aadhaar.EKYC.Infrastructure.Options;
using Aadhaar.EKYC.Infrastructure.Crypto;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml.Linq;

namespace Aadhaar.EKYC.Infrastructure.Builders
{
    public class OtpAuthXmlBuilder
    {
        private readonly UidaiOptions _options;
        private readonly OtpEncryptionService _crypto;

        public OtpAuthXmlBuilder(UidaiOptions options, OtpEncryptionService crypto)
        {
            _options = options;
            _crypto = crypto;
        }

        public XDocument AuthXml(OtpVerifyGatewayRequest request, string ts, byte[] sessionKey)
        {
            XNamespace ns = "http://www.uidai.gov.in/authentication/uid-auth-request/2.0";

            var encryptionCert = new X509Certificate2(_options.UidaiCertPath);
            string ci = encryptionCert.NotAfter.ToString("yyyyMMdd");

            string txn = "UKC:" + request.TransactionId;

            string pidXml =
            $"<pid ts=\"{ts}\" ver=\"2.0\" wadh=\"ldvVqwS52zsXrgzERU9c1EWRWv3EKoT6FpxjkzwPgEI=\">" +
            $"<Pv otp=\"{request.Otp.Trim()}\"/>" +
            $"</pid>";

            byte[] pidBytes = Encoding.UTF8.GetBytes(pidXml);

            // ✅ FIXED (ONLY CHANGE)
            string encryptedPid = _crypto.EncryptPid(pidXml, ts, sessionKey);
            string hmac = _crypto.GenerateHmac(pidBytes, sessionKey, ts);

            using RSA rsa = encryptionCert.GetRSAPublicKey();
            byte[] encryptedSkey = rsa.Encrypt(sessionKey, RSAEncryptionPadding.Pkcs1);

            return new XDocument(
                new XDeclaration("1.0", "UTF-8", "no"),
                new XElement(ns + "Auth",
                    new XAttribute("uid", request.AadhaarNumber),
                    new XAttribute("rc", "Y"),
                    new XAttribute("tid", ""),
                    new XAttribute("ac", _options.KUACode),
                    new XAttribute("sa", _options.SUBKUACode),
                    new XAttribute("ver", "2.5"),
                    new XAttribute("txn", txn),
                    new XAttribute("lk", _options.LicenseKeyKUA),

                    new XElement(ns + "Uses",
                        new XAttribute("pi", "n"),
                        new XAttribute("pa", "n"),
                        new XAttribute("pfa", "n"),
                        new XAttribute("bio", "n"),
                        new XAttribute("pin", "n"),
                        new XAttribute("otp", "y")),

                    new XElement(ns + "Meta",
                        new XAttribute("rdsId", ""),
                        new XAttribute("rdsVer", ""),
                        new XAttribute("dpId", ""),
                        new XAttribute("dc", ""),
                        new XAttribute("mi", ""),
                        new XAttribute("mc", "")),

                    new XElement(ns + "Skey",
                        new XAttribute("ci", ci),
                        Convert.ToBase64String(encryptedSkey)),

                    new XElement(ns + "Data",
                        new XAttribute("type", "X"),
                        encryptedPid),

                    new XElement(ns + "Hmac", hmac)
                )
            );
        }

        public XDocument KycXml(string signedAuthXml)
        {
            XNamespace KycXml = "http://www.uidai.gov.in/kyc/uid-kyc-request/1.0";

            return new XDocument(
                new XDeclaration("1.0", "UTF-8", "no"),
                new XElement(KycXml + "Kyc",
                    new XAttribute("ver", "2.5"),
                    new XAttribute("ra", "O"),
                    new XAttribute("rc", "Y"),
                    new XAttribute("lr", "N"),
                    new XAttribute("de", "N"),
                    new XAttribute("pfr", "Y"),
                    new XElement(KycXml + "Rad",
                        Convert.ToBase64String(
                            System.Text.Encoding.UTF8.GetBytes(signedAuthXml)
                        ))
                )
            );
        }
    }
}