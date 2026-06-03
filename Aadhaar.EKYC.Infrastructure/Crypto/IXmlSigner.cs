using System.Xml.Linq;

namespace Aadhaar.EKYC.Infrastructure.Crypto.Interface
{
    public interface IXmlSigner
    {

        string SignXml_HSM(string xml);
        // string SignXmlUsingPfx(XDocument xml);
        string SignXmlUsingPfx(XDocument xml);
    }
}