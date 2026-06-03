using Aadhaar.EKYC.Application.DTOs.OTP;
using Aadhaar.EKYC.Infrastructure.Helper;
using System.Text;
using System.Xml.Linq;

namespace Aadhaar.EKYC.Infrastructure.Parsers
{
    public class OtpResponseParser
    {
        public OtpGatewayResult ParseResponse(string responsexml)
        {
            if (string.IsNullOrWhiteSpace(responsexml))
            {
                return Fail(
                    "EMPTY_RESPONSE",
                    "Empty Response"
                );
            }

            responsexml = responsexml.Trim();

            if (!responsexml.Contains("<"))
            {
                return Fail(
                    "NON_XML",
                    "Non XML Response"
                );
            }

            try
            {
                XDocument doc =
                    XDocument.Parse(responsexml);

                // ============================================
                // FIND RESPONSE NODE
                // ============================================

                XElement? responseNode =

                    doc.Descendants()
                        .FirstOrDefault(x =>
                            x.Name.LocalName == "Resp")

                              ??
                    doc.Descendants()
                      .FirstOrDefault(x =>
                          x.Name.LocalName == "OtpRes")
                              ??

                    doc.Descendants()
                        .FirstOrDefault(x =>
                            x.Name.LocalName == "AuthRes")

                             ??

                    doc.Descendants()
                        .FirstOrDefault(x =>
                            x.Name.LocalName == "KycRes");


                if (responseNode == null)
                {
                    return Fail(
                        "INVALID_RESPONSE",
                        "Response node not found"
                    );
                }


                // ============================================
                // SUCCESS / FAILURE
                // ============================================

                string? ret =
                    responseNode
                        .Attribute("ret")
                        ?.Value
                        ?.ToLower();


                // ============================================
                // SUCCESS RESPONSE
                // ============================================

                if (ret == "y")
                {
                    string successMessage =
                           responseNode.Name.LocalName switch
                  {
                         "OtpRes" => "OTP Sent Successfully",

                         "AuthRes" => "Authentication Successful",

                         "KycRes" => "KYC Successful",

                         "Resp" => "Request Successful",

                         _ => "Success"
                   };
                    return new OtpGatewayResult
                    {
                        IsSuccess = true,
                        ResponseXml = responsexml
                    };
                }


                // ============================================
                // OUTER ERROR CODE
                // ============================================

                string errorCode =
                    responseNode
                        .Attribute("err")
                        ?.Value

                    ??

                    responseNode
                        .Attribute("actn")
                        ?.Value

                    ??

                    "UNKNOWN";


                // ============================================
                // TRY TO EXTRACT INNER UIDAI ERROR
                // ============================================

                try
                {
                    var kycResNode = responseNode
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
                        XDocument kycDoc =
                            XDocument.Parse(decodedKyc);

                        // FIND RAR
                        var rarNode = kycDoc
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
                                string? actn =
                                    authRes.Attribute("actn")?.Value;

                                string? innerErr =
                                    authRes.Attribute("err")?.Value;

                                // PRIORITY:
                                // actn -> inner err -> outer err

                                errorCode =
                                    actn
                                    ?? innerErr
                                    ?? errorCode;
                            }
                        }
                    }
                }
                catch
                {
                    // fallback to outer error
                }


                // ============================================
                // FINAL ERROR RESPONSE
                // ============================================

                return new OtpGatewayResult
                {
                    IsSuccess = false,

                    ErrorCode = errorCode,

                    ErrorMessage =
                        EkycErrorMapper
                            .GetErrorMessage(errorCode),

                    ResponseXml = responsexml
                };
            }
            catch (Exception ex)
            {
                return Fail(
                    "PARSE_ERROR",
                    ex.Message
                );
            }
        }
        private static OtpGatewayResult Fail(string code, string msg) =>
            new()
            {
                IsSuccess = false,
                ErrorCode = code,
                ErrorMessage = msg
            };
    }
}