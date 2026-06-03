using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Aadhaar.EKYC.Infrastructure.Crypto
{
    public  interface IXmlSigner
    {

        string SignXml_HSM(string xml);
        string SignXmlUsingPfx(XDocument xml);
    }
}
