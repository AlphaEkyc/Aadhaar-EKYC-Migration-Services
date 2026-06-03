using Aadhaar.EKYC.Application.DTOs.Biometric;
using System;
using System.Linq;
using System.Xml.Linq;

namespace Aadhaar.EKYC.Infrastructure.Parsers
{
    public class PidDataParser
    {
        public ParsedPidData ParsePidData(string xml)
        {
            var doc = XDocument.Parse(xml);
            var root = doc.Root;

            if (root == null || root.Name.LocalName != "PidData")
                throw new Exception("Invalid PID XML");

            var device = root.Element("DeviceInfo");
            var skey = root.Element("Skey");
            var data = root.Element("Data");
            var hmac = root.Element("Hmac");

            if (device == null || skey == null || data == null || hmac == null)
                throw new Exception("Missing required PID elements");

            var tsParam = device.Element("additional_info")
                ?.Elements("Param")
                ?.FirstOrDefault(x => x.Attribute("name")?.Value == "ts");

            string ts = tsParam?.Attribute("value")?.Value;

            if (string.IsNullOrEmpty(ts))
                throw new Exception("Timestamp missing");

            if (string.IsNullOrWhiteSpace(skey.Value) ||
                string.IsNullOrWhiteSpace(data.Value) ||
                string.IsNullOrWhiteSpace(hmac.Value))
            {
                throw new Exception("Invalid PID values");
            }

            return new ParsedPidData
            {
                EncryptedSessionKey = skey.Value,
                Ci = skey.Attribute("ci")?.Value,

                Hmac = hmac.Value,
                EncryptedPid = data.Value,
                PidTimestamp = ts,

                RdsId = device.Attribute("rdsId")?.Value,
                RdsVersion = device.Attribute("rdsVer")?.Value,
                DpId = device.Attribute("dpId")?.Value,
                Dc = device.Attribute("dc")?.Value,
                Mi = device.Attribute("mi")?.Value,
                Mc = device.Attribute("mc")?.Value,
            };
        }
    }
}