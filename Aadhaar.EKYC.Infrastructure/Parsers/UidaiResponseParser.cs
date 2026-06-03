using Aadhaar.EKYC.Application.DTOs.Biometric;
using Aadhaar.EKYC.Infrastructure.Crypto;
using Aadhaar.EKYC.Infrastructure.Helper;
using Aadhaar.EKYC.Infrastructure.Options;
using System;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace Aadhaar.EKYC.Infrastructure.Parsers
{
    public class UidaiResponseParser
    {
        private readonly UidaiOptions _options;

        public UidaiResponseParser(UidaiOptions options)
        {
            _options = options;
        }

        public BiometricGatewayResult ParseResponse(string responseXml)
        {
            if (string.IsNullOrWhiteSpace(responseXml))
                return new BiometricGatewayResult
                {
                    IsSuccess = false,
                    ErrorCode = "EMPTY",
                    ErrorMessage = "Empty response from UIDAI"
                };

            if (!responseXml.Trim().StartsWith("<"))
                throw new InvalidOperationException("Invalid XML received: " + responseXml);

            XDocument doc;
            try
            {
                doc = XDocument.Parse(responseXml);
            }
            catch
            {
                return new BiometricGatewayResult
                {
                    IsSuccess = false,
                    ErrorCode = "INVALID_XML",
                    ErrorMessage = "Invalid XML from UIDAI",
                    ResponseXml = responseXml
                };
            }

            XElement root = doc.Root;

            if (root == null)
                return new BiometricGatewayResult
                {
                    IsSuccess = false,
                    ErrorCode = "NO_ROOT",
                    ErrorMessage = "Invalid response structure"
                };

            string ret = root.Attribute("ret")?.Value;


            if (!string.Equals(ret, "Y", StringComparison.OrdinalIgnoreCase))
            {
                string errorCode = root.Attribute("err")?.Value ?? "UNKNOWN";


                if (errorCode == "K-100")
                {
                    try
                    {
                        // FIND kycRes NODE
                        var kycResNode = root
                            .Descendants()
                            .FirstOrDefault(x =>
                                x.Name.LocalName == "kycRes");

                        if (kycResNode != null)
                        {
                            // LEVEL 1 BASE64 DECODE
                            string decodedKyc =
                                Encoding.UTF8.GetString(
                                    Convert.FromBase64String(
                                        kycResNode.Value));

                            // PARSE KYC XML
                            XDocument kycdoc =
                                XDocument.Parse(decodedKyc);

                            // FIND RAR NODE
                            var rarNode = kycdoc
                                .Descendants()
                                .FirstOrDefault(x =>
                                    x.Name.LocalName == "Rar");

                            if (rarNode != null)
                            {
                                // LEVEL 2 BASE64 DECODE
                                string decodedRar =
                                    Encoding.UTF8.GetString(
                                        Convert.FromBase64String(
                                            rarNode.Value));

                                // PARSE INNER AUTH XML
                                XDocument rarDoc =
                                    XDocument.Parse(decodedRar);

                                var authRes = rarDoc
                                    .Descendants()
                                    .FirstOrDefault(x =>
                                        x.Name.LocalName == "AuthRes");

                                if (authRes != null)
                                {
                                    string? innerError =
                                        authRes.Attribute("actn")?.Value
                                        ??
                                        authRes.Attribute("err")?.Value;

                                    if (!string.IsNullOrWhiteSpace(innerError))
                                    {
                                        errorCode = innerError;
                                    }
                                }
                            }
                        }
                    }
                    catch
                    {
                        // fallback to original K-100
                    }
                }



                string errorMessage =
           EkycErrorMapper.GetErrorMessage(errorCode);
                return new BiometricGatewayResult
                {
                    IsSuccess = false,
                    ErrorCode = errorCode,
                    ErrorMessage = errorMessage,
                    ResponseXml = responseXml
                };
            }
            // 🟢 SUCCESS FLOW

            // ✅ FIXED (AS PER YOUR OLD CODE)
            string encryptedKyc =
                root.Element("kycRes")?.Value ??
                root.Descendants().FirstOrDefault(x => x.Name.LocalName == "kycRes")?.Value;

            if (string.IsNullOrWhiteSpace(encryptedKyc))
            {
                return new BiometricGatewayResult
                {
                    IsSuccess = false,
                    ErrorCode = "NO_KYC",
                    ErrorMessage = "KYC block missing",
                    ResponseXml = responseXml
                };
            }

            // 🔓 Step 1: Base64 Decode
            byte[] encryptedBytes;
            try
            {
                encryptedBytes = Convert.FromBase64String(encryptedKyc);
            }
            catch
            {
                return new BiometricGatewayResult
                {
                    IsSuccess = false,
                    ErrorCode = "INVALID_BASE64",
                    ErrorMessage = "Invalid KYC data"
                };
            }

            // 🔓 Step 2: Decrypt
            var decryptor = new UidaiDecryptor(
                _options.EncCertificatePath,
                _options.EncCertificatePass
            );

            byte[] decryptedBytes = decryptor.Decrypt(encryptedBytes);

            string decryptedXml = Encoding.UTF8.GetString(decryptedBytes);

            // ✅ DEBUG PRINT (YOUR REQUEST)
            Console.WriteLine("===== DECRYPTED XML =====");
            Console.WriteLine(decryptedXml);
            Console.WriteLine("===== END XML =====");

            var result = new BiometricGatewayResult
            {
                IsSuccess = true,
                ResponseXml = responseXml,
                DecryptedData = decryptedXml
            };

            // 🔍 Parse XML
            XDocument kycDoc = XDocument.Parse(decryptedXml);

            var uidData = kycDoc.Descendants().FirstOrDefault(x => x.Name.LocalName == "UidData");
            var poi = kycDoc.Descendants().FirstOrDefault(x => x.Name.LocalName == "Poi");
            var poa = kycDoc.Descendants().FirstOrDefault(x => x.Name.LocalName == "Poa");
            var pht = kycDoc.Descendants().FirstOrDefault(x => x.Name.LocalName == "Pht");
            var prn = kycDoc.Descendants().FirstOrDefault(x => x.Name.LocalName == "Prn");

            if (uidData != null)
            {
                result.AadhaarNumber = uidData.Attribute("uid")?.Value;
                result.UIDToken = uidData.Attribute("tkn")?.Value;
            }

            if (poi != null)
            {
                result.Name = poi.Attribute("name")?.Value;
                result.Dob = poi.Attribute("dob")?.Value;
                result.Gender = poi.Attribute("gender")?.Value;

                result.Phone = poi.Attribute("phone")?.Value;
                result.Email = poi.Attribute("email")?.Value;
            }
             
            if (poa != null)
            {
                result.CareOfPerson = poa.Attribute("co")?.Value;
                result.Landmark = poa.Attribute("lm")?.Value;
                result.House = poa.Attribute("house")?.Value;
                result.Street = poa.Attribute("street")?.Value;
                result.Locality = poa.Attribute("loc")?.Value;
                result.City = poa.Attribute("vtc")?.Value;
                result.District = poa.Attribute("dist")?.Value;
                result.SubDistrict = poa.Attribute("subdist")?.Value;
                result.PostOfficeName = poa.Attribute("po")?.Value;
                result.State = poa.Attribute("state")?.Value;
                result.Country = poa.Attribute("country")?.Value;
                result.PinCode = poa.Attribute("pc")?.Value;

                result.FullAddress =
                    $"{result.House} {result.Street} {result.Locality} {result.City} {result.District} {result.State} {result.PinCode}";
            }

            if (pht != null)
            {
                result.PhotoBase64 = pht.Value;
            }

            if (prn != null)
            {
                result.AadhaarPrint = prn.Value;
            }

            result.TimeToLive = kycDoc.Root?.Attribute("ttl")?.Value;

            return result;
        }
    }
}