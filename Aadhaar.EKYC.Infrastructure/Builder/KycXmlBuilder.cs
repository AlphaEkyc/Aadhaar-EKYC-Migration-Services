using System;
using System.Text;
using System.Xml.Linq;

namespace Aadhaar.EKYC.Infrastructure.Builders
{
    public class KycXmlBuilder
    {
        public XDocument buildKycXml(string authxml, string ra)
        {
            if (string.IsNullOrWhiteSpace(authxml))
                throw new ArgumentNullException("Signed Auth XML is empty");

            string cleanAuthXml = authxml;

            string base64Auth =
                Convert.ToBase64String(Encoding.UTF8.GetBytes(cleanAuthXml));

            XNamespace ns = "http://www.uidai.gov.in/kyc/uid-kyc-request/1.0";

            return new XDocument(
                new XDeclaration("1.0", "utf-8", "no"),
                new XElement(ns + "Kyc",
                    new XAttribute("ver", "2.5"),
                    new XAttribute("ra", ra),
                    new XAttribute("rc", "Y"),
                    new XAttribute("lr", "N"),
                    new XAttribute("de", "N"),
                    new XAttribute("pfr", "Y"),
                    new XElement(ns + "Rad", base64Auth)
                )
            );
        }
    }
}