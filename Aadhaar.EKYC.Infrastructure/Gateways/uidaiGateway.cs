using Aadhaar.EKYC.Application.DTOs.OTP;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Infrastructure.Builders;
using Aadhaar.EKYC.Infrastructure.Services;
using Aadhaar.EKYC.Infrastructure.Parsers;
using Aadhaar.EKYC.Infrastructure.Crypto;
using Aadhaar.EKYC.Infrastructure.Options;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using Aadhaar.EKYC.Infrastructure.Helper;

namespace Aadhaar.EKYC.Infrastructure.Gateways
{
    public class uidaiGateway : IOtpGateway
    {
        private readonly OtpXmlBuilder _otpBuilder;
        private readonly OtpAuthXmlBuilder _authBuilder;
        private readonly OtpEncryptionService _crypto;
        private readonly OtpApiService _api;
        private readonly OtpResponseParser _parser;
        private readonly XmlSigningService _signer;
        private readonly UidaiOptions _options;

        public uidaiGateway(
            OtpXmlBuilder otpBuilder,
            OtpAuthXmlBuilder authBuilder,
            OtpEncryptionService crypto,
            OtpApiService api,
            OtpResponseParser parser,
            XmlSigningService signer,
            IOptions<UidaiOptions> options)
        {
            _otpBuilder = otpBuilder;
            _authBuilder = authBuilder;
            _crypto = crypto;
            _api = api;
            _parser = parser;
            _signer = signer;
            _options = options.Value;
        }

        // ================= OTP REQUEST =================
        public async Task<OtpGatewayResult> RequestOtpAsync(OtpGatewayRequest request)
        {
            string ts = IndianTimeHelper.GetIndianTimestamp();

            // ✅ Builder
            XDocument xml = _otpBuilder.BuildOtpXml(request, ts);

            // ✅ Sign
            string signedXml = _signer.SignXml(xml);

            // ✅ API Call
            string responseXml = await _api.sendToUidaiAsync(signedXml, request.RouteKey);

            // ✅ Parse
            var result = _parser.ParseResponse(responseXml);

            result.RequestXml = signedXml;
            result.OriginalOtpTs = ts;

            return result;
        }

        // ================= OTP VERIFY =================
        public async Task<OtpGatewayResult> VerifyOtpAsync(OtpVerifyGatewayRequest request)
        {
            try
            {
                Console.WriteLine("===== VERIFY OTP START =====");
                byte[] sessionKey = new byte[32];
                RandomNumberGenerator.Fill(sessionKey);
                Console.WriteLine("Session Key Generated");
                // ✅ Build Auth XML
                XDocument authXml = _authBuilder.AuthXml(request, request.OriginalOtpTs, sessionKey);
                Console.WriteLine("===== AUTH XML =====");
                Console.WriteLine(authXml);

                // ✅ Sign Auth
                string signedAuth = _signer.SignXml(authXml);
                Console.WriteLine("===== SIGNED AUTH XML =====");
                Console.WriteLine(signedAuth);

                // ✅ Build KYC XML
                XDocument kycXml = _authBuilder.KycXml(signedAuth);
                Console.WriteLine("===== KYC XML =====");
                Console.WriteLine(kycXml);

                string finalXml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + _signer.SignXml(kycXml);
                Console.WriteLine("===== FINAL XML =====");
                Console.WriteLine(finalXml);
                // ✅ API Call
                Console.WriteLine("===== CALLING UIDAI =====");
                string responseXml = await _api.sendToUidaiAsync(finalXml, request.RouteKey, true);
                Console.WriteLine("===== UIDAI RAW RESPONSE =====");

                Console.WriteLine(responseXml);
                // ✅ Parse Response
                var result = _parser.ParseResponse(responseXml);
                Console.WriteLine("===== RESPONSE PARSED =====");
                // ✅ KEEP YOUR ORIGINAL DECRYPT LOGIC (NO CHANGE)
                if (result.IsSuccess)
                {
                    try
                    {
                        XDocument resDoc = XDocument.Parse(responseXml);

                        string encryptedKyc =
                            resDoc.Root.Element("kycRes")?.Value ??
                            resDoc.Root.Descendants().FirstOrDefault(x => x.Name.LocalName == "kycRes")?.Value;

                        if (!string.IsNullOrEmpty(encryptedKyc))
                        {
                            byte[] encryptedBytes = Convert.FromBase64String(encryptedKyc);

                            var decryptor = new UidaiDecryptor(
                                _options.EncCertificatePath,
                                _options.EncCertificatePass
                            );

                            byte[] decryptedBytes = decryptor.Decrypt(encryptedBytes);

                            string decryptedXml = Encoding.UTF8.GetString(decryptedBytes);
                            result.DecryptedData = decryptedXml;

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
                                result.FullName = poi.Attribute("name")?.Value;
                                result.DateOfBirth = poi.Attribute("dob")?.Value;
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

                        }
                    }
                    catch (Exception ex)
                    {
                        result.IsSuccess = false;
                        result.ErrorMessage = "Decryption Failed: " + ex.Message;
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("===== VERIFY OTP ERROR =====");

                Console.WriteLine(ex.ToString());

                throw;
            }
        }
    }
}