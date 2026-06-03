using Aadhaar.EKYC.Infrastructure.Crypto.Interface;
using Aadhaar.EKYC.Infrastructure.Options;
using System;
using System.Xml.Linq;

namespace Aadhaar.EKYC.Infrastructure.Services
{
    public class XmlSigningService
    {
        private readonly UidaiOptions _options;
        private readonly IXmlSigner _xmlsigner;

        public XmlSigningService(UidaiOptions options, IXmlSigner xmlSigner)
        {
            _options = options;
            _xmlsigner = xmlSigner;
        }

        public string SignXml(XDocument xml)
        {
            Console.WriteLine($"[DEBUG] Signing XML using mode: {(_options.UseHsm ? "HSM" : "PFX")}");

            if (_options.UseHsm)
            {
                return _xmlsigner.SignXml_HSM(xml.ToString());
            }

            return _xmlsigner.SignXmlUsingPfx(xml);
        }
    }
}