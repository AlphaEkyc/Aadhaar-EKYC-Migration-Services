using Aadhaar.EKYC.Application.DTOs.OTP;
using Aadhaar.EKYC.Domain.Enums;
using Aadhaar.EKYC.Infrastructure.Options;
using System.Xml.Linq;

namespace Aadhaar.EKYC.Infrastructure.Builders
{
    public class OtpXmlBuilder
    {
        private readonly UidaiOptions _options;

        public OtpXmlBuilder(UidaiOptions options)
        {
            _options = options;
        }

        public XDocument BuildOtpXml(OtpGatewayRequest request, string ts)
        {
            XNamespace ns = "http://www.uidai.gov.in/authentication/otp/1.0";

            string otpType = request.AadhaarIDType switch
            {
                AadhaarIDType.Aadhaar => "A",
                AadhaarIDType.EncryptedAadhaar => "E",
                AadhaarIDType.VirtualId => "V",
                AadhaarIDType.UIDToken => "T",
                AadhaarIDType.Mobile => "M",
                _ => "A"
            };

            return new XDocument(
                new XElement(ns + "Otp",
                    new XAttribute("uid", request.AadhaarNumber),
                    new XAttribute("ac", _options.KUACode),
                    new XAttribute("sa", _options.SUBKUACode),
                    new XAttribute("ver", "2.5"),
                    new XAttribute("txn", request.TransactionId),
                    new XAttribute("ts", ts),
                    new XAttribute("lk", _options.LicenseKeyAUA),
                    new XAttribute("type", otpType),
                    new XElement(ns + "Opts",
                        new XAttribute("ch", "01"))
                )
            );
        }
    }
}