using Aadhaar.EKYC.Application.Common;
using Aadhaar.EKYC.Application.DTOs.Biometric;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Domain.Enums;
using Aadhaar.EKYC.Infrastructure.Crypto;
using Aadhaar.EKYC.Infrastructure.Crypto.Helper;
using Aadhaar.EKYC.Infrastructure.Crypto.Interface;
using Aadhaar.EKYC.Infrastructure.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Aadhaar.EKYC.Infrastructure.Gateways
{
    public class UidaiBiometricGateway : IBiometricGateway
    {
        private readonly HttpClient _httpClient;
        private readonly UidaiOptions _options;
        private readonly IXmlSigner _xmlsigner;
        private readonly IUidaiPayloadVerifier _payloadVerifier;
        private readonly IAesDecryptor _aesDecryptor;
        private readonly IUidaiPayloadVerifier _verify;
        public UidaiBiometricGateway(HttpClient httpClient, IOptions<UidaiOptions> options, IXmlSigner xmlSigner, IUidaiPayloadVerifier payloadVerifier, IAesDecryptor aesDecryptor, IUidaiPayloadVerifier Verify)
        {
            _xmlsigner = xmlSigner;
            _httpClient = httpClient;
            _options = options.Value;
            _payloadVerifier = payloadVerifier;
            _aesDecryptor = aesDecryptor;
            _verify = Verify;
        }
        public async Task<BiometricGatewayResult> sendAsync(BiometricGatewayRequest request)
        {

            Gaurd.AgainstNUllorEmpty(request.AadhaarNumber, nameof(request.AadhaarNumber));
            Gaurd.AgainstNUllorEmpty(request.RdsId, nameof(request.RdsId));
            Gaurd.AgainstNUllorEmpty(request.DeviceProviderId, nameof(request.DeviceProviderId));
            Gaurd.AgainstNUllorEmpty(request.EncryptedSessionKey, nameof(request.EncryptedSessionKey));
            Gaurd.AgainstNUllorEmpty(request.EncryptedPid, nameof(request.EncryptedPid));
            Gaurd.AgainstNUllorEmpty(request.Hmac, nameof(request.Hmac));
            Gaurd.AgainstNUllorEmpty(request.CertificateIdentifier, nameof(request.CertificateIdentifier));

            XDocument authXmlDoc = BuildAuthXml(request);

            string SignedAuthxml = signxml(authXmlDoc);
            if (string.IsNullOrWhiteSpace(SignedAuthxml))
                throw new InvalidOperationException("Signing Auth XML failed");

            XDocument Kycxml = buildKycXml(SignedAuthxml);

            string signedxml = signxml(Kycxml);
            if (string.IsNullOrWhiteSpace(signedxml))
                throw new InvalidOperationException("Signing KYC XML failed");

            //string responsexml = await SendAsyncUidai(signedxml,request);

            //return ParseResponse(responsexml);

            string responsexml = await SendAsyncUidai(signedxml, request);

            var result = ParseResponse(responsexml);
            result.RequestXml = signedxml;
            result.ResponseXml = responsexml;
            return result;
        }
        private XDocument BuildAuthXml(BiometricGatewayRequest request)
        {
            Gaurd.AgainstNull(request, nameof(request));
            XNamespace ns = "http://www.uidai.gov.in/authentication/uid-auth-request/2.0";

            string biometricCode = request.BiometricType == BiometricType.Fingerprint ? "FMR" :
                                   request.BiometricType == BiometricType.Iris ? "IIr" :
                                   throw new InvalidOperationException("Invalid biometric Type");

            return new XDocument(
                new XDeclaration("1,0", "utf-8", "no"),
                new XElement(ns + "Auth",
                new XAttribute("uid", request.AadhaarNumber),
                new XAttribute("rc", "Y"),
                new XAttribute("tid", "registered"),
                new XAttribute("ac", _options.KUACode),
                new XAttribute("sa", _options.SUBKUACode),
                new XAttribute("ver", "2.5"),
                new XAttribute("txn", request.TransactionId),
                new XAttribute("lk", _options.LicenseKey),
                    new XElement(ns + "Uses",
                    new XAttribute("pi", "n"),
                    new XAttribute("pa", "n"),
                new XAttribute("pfa", "n"),
                new XAttribute("bio", "y"),
                new XAttribute("bt", biometricCode),
                new XAttribute("pin", "n"),
                new XAttribute("otp", "n")
                ),
                    new XElement(ns + "Meta",
                         new XAttribute("rdsId", request.RdsId),
                new XAttribute("rdsVer", request.RdsVersion),
                new XAttribute("dpId", request.DeviceProviderId),
                new XAttribute("dc", request.DeviceCode),
                new XAttribute("mi", request.ModelId),
                new XAttribute("mc", request.MachineCode)
            ),
                    new XElement(ns + "Skey",
                    new XAttribute("ci", request.CertificateIdentifier),
                    request.EncryptedSessionKey
                    ),

                    new XElement(ns + "Data",
                    new XAttribute("type", "X"),
                    request.EncryptedPid
                    ),
                     new XElement(ns + "Hmac",
                        request.Hmac
                        )
                     )
                );
        }
        private XDocument buildKycXml(string authxml)
        {
            if (string.IsNullOrWhiteSpace(authxml))
                throw new ArgumentNullException("Signed Auth XMl is Empty");

            string base64Auth = Convert.ToBase64String(Encoding.UTF8.GetBytes(authxml));
            XNamespace ns = "http://www.uidai.gov.in/kyc/uid-kyc-request/1.0";

            return new XDocument(
                new XDeclaration("1.0", "utf-8", "no"),
                new XElement(ns + "KYC",
                    new XAttribute("ver", "2.5"),
                    new XAttribute("ra", "f"),
                    new XAttribute("rc", "Y"),
                    new XAttribute("lr", "N"),
                    new XAttribute("de", "N"),
                    new XAttribute("pfr", "Y"),
                    new XElement(ns + "Rad", base64Auth)
                )
            );
        }
        private string signxml(XDocument xml)
        {
            if (_options.UseHsm)
            {
                return _xmlsigner.SignXml_HSM(xml.ToString());
            }
            return _xmlsigner.SignXmlUsingPfx(xml);
        }
        //private async Task<string> SendAsyncUidai(string xml, string routeKey)
        //{
        //    if (string.IsNullOrWhiteSpace(routeKey))
        //        throw new InvalidOperationException("RouteKey missing for biometric request");

        //    using var content = new StringContent(xml, Encoding.UTF8, "application/xml");
        //    HttpResponseMessage responseMessage = await _httpClient.PostAsync(_options.DirectEndPoint + "/kyc", content);

        //    responseMessage.EnsureSuccessStatusCode();
        //    string body = await responseMessage.Content.ReadAsStringAsync();
        //    return body;
        //}
        private async Task<string> SendAsyncUidai(string signedXml, BiometricGatewayRequest req)
        {
            string uid0 = "0";
            string uid1 = "0";

            if (req.AadhaarIDType == AadhaarIDType.Aadhaar)
            {
                uid0 = req.AadhaarNumber.Substring(0, 1);
                uid1 = req.AadhaarNumber.Substring(1, 1);
            }

            //string path = $"/TIN/ASA/kyc/2.5/{_options.KUACode}/{uid0}/{uid1}/{Uri.EscapeDataString(_options.LicenseKey)}";
            string path = $"/kyc/2.5/{_options.KUACode}/{uid0}/{uid1}/{Uri.EscapeDataString(_options.LicenseKey)}";


            string fullUrl = new Uri(_httpClient.BaseAddress!, path).ToString();

            Console.WriteLine("===== UIDAI BIOMETRIC REQUEST =====");
            Console.WriteLine("URL:");
            Console.WriteLine(fullUrl);
            Console.WriteLine("SIGNED XML:");
            Console.WriteLine(signedXml);
            Console.WriteLine("===== END REQUEST =====");


            using var content = new StringContent(signedXml, Encoding.UTF8, "application/xml");

            HttpResponseMessage response = await _httpClient.PostAsync(path, content);
            string responseBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine("===== UIDAI RESPONSE =====");
            Console.WriteLine(responseBody);
            Console.WriteLine("==========================");
            Console.WriteLine("===== UIDAI BIOMETRIC RESPONSE =====");
            Console.WriteLine($"HTTP STATUS: {(int)response.StatusCode}");
            Console.WriteLine("===== END RESPONSE =====");

            return await response.Content.ReadAsStringAsync();
        }



        //private BiometricGatewayResult ParseResponse(string responseXml)
        //{
        //    if (string.IsNullOrWhiteSpace(responseXml))
        //        throw new InvalidOperationException("UIDAI response is empty");
        //      XDocument outerDoc;
        //    try
        //    {
        //        outerDoc = XDocument.Parse(responseXml);
        //    }
        //    catch
        //    {
        //        throw new InvalidOperationException("Invalid XML received from UIDAI");
        //    }

        //    XElement root = outerDoc.Root
        //        ?? throw new InvalidOperationException("KYC response root missing");

        //    XNamespace ns = root.Name.Namespace;

        //    string ret = root.Attribute("ret")?.Value ?? "n";

        //    // FAILURE PATH (RAR / AuthRes)

        //    if (ret != "y")
        //    {
        //        // Case 1: direct error
        //        string errorCode =
        //            root.Attribute("err")?.Value ?? root.Attribute("actn")?.Value;

        //        // Case 2: nested RAR
        //        XElement rarElement = root.Element(ns + "Rar");
        //        if (string.IsNullOrWhiteSpace(errorCode) && rarElement != null)
        //        {
        //            string rarBase64 = rarElement.Value;
        //            string rarXml = Encoding.UTF8.GetString(Convert.FromBase64String(rarBase64));

        //            XDocument rarDoc = XDocument.Parse(rarXml);
        //            XElement authRes = rarDoc.Root?.Element("AuthRes");

        //            errorCode =
        //                authRes?.Attribute("actn")?.Value ??
        //                authRes?.Attribute("err")?.Value ??
        //                "UNKNOWN";
        //        }

        //        return new BiometricGatewayResult
        //        {
        //            IsSuccess = false,
        //            ErrorCode = errorCode ?? "UNKNOWN",
        //            ErrorMessage = "Biometric eKYC failed"
        //        };
        //    }
        //    XElement kycResElement = root.Element(ns + "KycRes");
        //    if (kycResElement == null || string.IsNullOrWhiteSpace(kycResElement.Value))
        //        throw new InvalidOperationException("Encrypted KYC block missing");

        //    byte[] encryptedBytes;
        //    try
        //    {
        //        encryptedBytes = Convert.FromBase64String(kycResElement.Value);
        //    }
        //    catch
        //    {
        //        throw new InvalidOperationException("KYC block is not valid Base64");
        //    }

        //    // Decrypt (HSM / PFX hidden behind service)
        //    byte[] decryptedBytes = _verify.Process(encryptedBytes);
        //    if (decryptedBytes == null || decryptedBytes.Length == 0)
        //        throw new InvalidOperationException("Decryption failed");

        //    // Verify hash + extract payload
        //    byte[] verifiedPayload =
        //        _payloadVerifier.VerifyAndExtractPayLoad(decryptedBytes);

        //    string decryptedXml = Encoding.UTF8.GetString(verifiedPayload);

        //    XDocument decryptedDoc;
        //    try
        //    {
        //        decryptedDoc = XDocument.Parse(decryptedXml);
        //    }
        //    catch
        //    {
        //        throw new InvalidOperationException("Decrypted KYC XML is invalid");
        //    }

        //    XElement uidData = decryptedDoc.Root
        //        ?? throw new InvalidOperationException("UidData root missing");

        //    XElement poi = uidData.Element("Poi");

        //    return new BiometricGatewayResult
        //    {
        //        IsSuccess = true,

        //        UidaiResponseCode = root.Attribute("code")?.Value,
        //        UidaiResponseTimestamp =
        //UidaiTimestampParser.Parse(root.Attribute("ts")?.Value),

        //        AadhaarNumber = uidData.Attribute("uid")?.Value,
        //        Name = poi?.Attribute("name")?.Value,
        //        Dob = poi?.Attribute("dob")?.Value,
        //        Gender = poi?.Attribute("gender")?.Value
        //    };

        //}
        private BiometricGatewayResult ParseResponse(string responseXml)
        {
            if (string.IsNullOrWhiteSpace(responseXml))
                return new BiometricGatewayResult
                {
                    IsSuccess = false,
                    ErrorCode = "EMPTY",
                    ErrorMessage = "Empty response from UIDAI"
                };
            if (!responseXml.Trim().StartsWith("<"))
            {
                throw new InvalidOperationException("Invalid XML received: " + responseXml);
            }
            XDocument outerDoc;
            try
            {
                outerDoc = XDocument.Parse(responseXml);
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

            XElement root = outerDoc.Root;
            if (root == null)
            {
                return new BiometricGatewayResult
                {
                    IsSuccess = false,
                    ErrorCode = "NO_ROOT",
                    ErrorMessage = "Invalid response structure"
                };
            }

            XNamespace ns = root.Name.Namespace;

            string ret = root.Attribute("ret")?.Value;

            // 🔴 HANDLE FAILURE
            if (ret != "y")
            {
                string errorCode = root.Attribute("err")?.Value ?? "UNKNOWN";

                try
                {
                    XElement rarElement = root.Element(ns + "Rar");
                    if (rarElement != null && !string.IsNullOrWhiteSpace(rarElement.Value))
                    {
                        byte[] rarBytes = Convert.FromBase64String(rarElement.Value);
                        string rarXml = Encoding.UTF8.GetString(rarBytes);

                        var rarDoc = XDocument.Parse(rarXml);
                        var authRes = rarDoc.Root?.Element("AuthRes");

                        errorCode = authRes?.Attribute("err")?.Value ?? errorCode;
                    }
                }
                catch
                {
                    // ignore parsing error safely
                }

                return new BiometricGatewayResult
                {
                    IsSuccess = false,
                    ErrorCode = errorCode,
                    ErrorMessage = "Biometric eKYC failed",
                    ResponseXml = responseXml
                };
            }

            // 🟢 SUCCESS FLOW

            XElement kycResElement = root.Element(ns + "KycRes");

            if (kycResElement == null || string.IsNullOrWhiteSpace(kycResElement.Value))
            {
                return new BiometricGatewayResult
                {
                    IsSuccess = false,
                    ErrorCode = "NO_KYC",
                    ErrorMessage = "KYC block missing",
                    ResponseXml = responseXml
                };
            }

            byte[] encryptedBytes;
            try
            {
                encryptedBytes = Convert.FromBase64String(kycResElement.Value);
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

            byte[] decryptedBytes;
            try
            {
                decryptedBytes = _verify.Process(encryptedBytes);
            }
            catch (Exception ex)
            {
                return new BiometricGatewayResult
                {
                    IsSuccess = false,
                    ErrorCode = "DECRYPT_FAIL",
                    ErrorMessage = ex.Message
                };
            }

            if (decryptedBytes == null || decryptedBytes.Length == 0)
            {
                return new BiometricGatewayResult
                {
                    IsSuccess = false,
                    ErrorCode = "EMPTY_DECRYPT",
                    ErrorMessage = "Decryption failed"
                };
            }

            byte[] verifiedPayload;
            try
            {
                verifiedPayload = _payloadVerifier.VerifyAndExtractPayLoad(decryptedBytes);
            }
            catch (Exception ex)
            {
                return new BiometricGatewayResult
                {
                    IsSuccess = false,
                    ErrorCode = "VERIFY_FAIL",
                    ErrorMessage = ex.Message
                };
            }

            string decryptedXml = Encoding.UTF8.GetString(verifiedPayload);

            XDocument decryptedDoc;
            try
            {
                decryptedDoc = XDocument.Parse(decryptedXml);
            }
            catch
            {
                return new BiometricGatewayResult
                {
                    IsSuccess = false,
                    ErrorCode = "INVALID_DECRYPT_XML",
                    ErrorMessage = "Invalid decrypted XML"
                };
            }

            XElement uidData = decryptedDoc.Root;
            XElement poi = uidData?.Element("Poi");

            return new BiometricGatewayResult
            {
                IsSuccess = true,
                UidaiResponseCode = root.Attribute("code")?.Value,
                UidaiResponseTimestamp = UidaiTimestampParser.Parse(root.Attribute("ts")?.Value),
                AadhaarNumber = uidData?.Attribute("uid")?.Value,
                Name = poi?.Attribute("name")?.Value,
                Dob = poi?.Attribute("dob")?.Value,
                Gender = poi?.Attribute("gender")?.Value,
                ResponseXml = responseXml
            };
        }
    }
}
