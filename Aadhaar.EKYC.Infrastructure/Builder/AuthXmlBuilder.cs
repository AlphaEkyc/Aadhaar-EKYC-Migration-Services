using Aadhaar.EKYC.Application.Common;
using Aadhaar.EKYC.Application.DTOs.Biometric;
using Aadhaar.EKYC.Infrastructure.Options;
using System;
using System.Xml.Linq;

namespace Aadhaar.EKYC.Infrastructure.Builders
{
    public class AuthXmlBuilder
    {
        private readonly UidaiOptions _options;

        public AuthXmlBuilder(UidaiOptions options)
        {
            _options = options;
        }

        public XDocument BuildAuthXml(BiometricGatewayRequest request, string bt)
        {
            Gaurd.AgainstNull(request, nameof(request));
            XNamespace ns = "http://www.uidai.gov.in/authentication/uid-auth-request/2.0";
            XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";

            return new XDocument(
                new XDeclaration("1.0", "utf-8", "no"),
                new XElement(ns + "Auth",

                        new XAttribute("uid", request.AadhaarNumber),
                new XAttribute("rc", "Y"),
                new XAttribute("tid", "registered"),
                new XAttribute("ac", _options.KUACode),
                new XAttribute("sa", _options.SUBKUACode),
                new XAttribute("ver", "2.5"),
                new XAttribute("txn", request.TransactionId),
                new XAttribute("ts", request.TimestampUtc),
                new XAttribute("lk", _options.LicenseKeyKUA),
                    new XElement(ns + "Uses",
                    new XAttribute("pi", "n"),
                    new XAttribute("pa", "n"),
                new XAttribute("pfa", "n"),
                new XAttribute("bio", "y"),
                new XAttribute("bt", bt),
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
    }
}