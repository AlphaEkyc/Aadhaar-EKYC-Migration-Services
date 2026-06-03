using Aadhaar.EKYC.Application.DTOs.OTP;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Domain.Enums;
using Aadhaar.EKYC.Infrastructure.Crypto;
using Aadhaar.EKYC.Infrastructure.Options;
using Microsoft.Extensions.Options;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Xml.Linq;
namespace Aadhaar.EKYC.Infrastructure.Gateways
{
    public class uidaiGateway : IOtpGateway
    {
        private readonly HttpClient _httpclient;
        private readonly UidaiOptions _options;
        private readonly IXmlSigner _xmlsigner;
        public uidaiGateway(HttpClient httpClient, IOptions <UidaiOptions> options,IXmlSigner xmlSigner)
        {
            _httpclient = httpClient;
            _options = options.Value;
            _xmlsigner = xmlSigner;
        }
        public async Task<OtpGatewayResult> RequestOtpAsync(OtpGatewayRequest request)
        {
            XDocument otpxml = BuildOtpXml(request);
            string signedxml = SignXml(otpxml);
            //string responsexml = await sendToUidaiAsync(signedxml);
            string responsexml = await sendToUidaiAsync(signedxml, request.RouteKey);

            //return ParseResPonse(responsexml);
            var result = ParseResPonse(responsexml);

            result.RequestXml = signedxml;
            return result;         

        }
        private XDocument BuildOtpXml(OtpGatewayRequest request)
        {
            XNamespace ns = XNamespace.Get("http://www.uidai.gov.in/authentication/otp/1.0");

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
                new XDeclaration("1.0", "UTF-8", "yes"),
                new XElement(ns + "Otp",
                new XAttribute("uid", request.AadhaarNumber),
                new XAttribute("ac", _options.KUACode),
                new XAttribute("sa", _options.SUBKUACode),
                new XAttribute("ver", "2.5"),
                new XAttribute("txn", request.TransactionId),
                new XAttribute("ts", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")),
                new XAttribute("lk", _options.LicenseKey),
                new XAttribute("type",otpType),
                new XElement(ns + "Opts",
                new XAttribute("ch","01"))
               ) );
        }
        private string SignXml(XDocument xml)
        {
            if (_options.UseHsm)
            {
                return _xmlsigner.SignXml_HSM(xml.ToString());
            }
            return _xmlsigner.SignXmlUsingPfx(xml);
        }
        private async Task<string> sendToUidaiAsync(string signedXml, string routeKey)
        {
            if (string.IsNullOrWhiteSpace(routeKey))
                throw new InvalidOperationException("RouteKey missing");

            // EXACT legacy behavior
            string payload =
                "eXml=" + Uri.EscapeDataString(routeKey + signedXml);

            string url = _options.DirectEndPoint; // same as old config

            // ================= LOGGING =================
            Console.WriteLine("========== NSDL OTP REQUEST ==========");
            Console.WriteLine("URL:");
            Console.WriteLine(url);
            Console.WriteLine();

            Console.WriteLine("ROUTE KEY:");
            Console.WriteLine(routeKey);
            Console.WriteLine();

            Console.WriteLine("SIGNED XML (RAW):");
            Console.WriteLine(signedXml);
            Console.WriteLine();

            Console.WriteLine("FINAL NSDL PAYLOAD:");
            Console.WriteLine(payload);
            Console.WriteLine("========== END REQUEST ===============");

            using var content =
                new StringContent(payload, Encoding.UTF8, "application/x-www-form-urlencoded");

            var response = await _httpclient.PostAsync(url, content);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }


        //private async Task<string> sendToUidaiAsync(string signedxml, OtpGatewayRequest req)
        //{
        //    string uid0 = "0";
        //    string uid1 = "0";
        //    if (req.AadhaarIDType == AadhaarIDType.Aadhaar)
        //    {
        //        uid0 = req.AadhaarNumber.Substring(0, 1);
        //        uid1 = req.AadhaarNumber.Substring(1, 1);
        //    }

        //    string path =
        //        $"/otp/2.5/{_options.KUACode}/{uid0}/{uid1}/{Uri.EscapeDataString(_options.LicenseKey)}";

        //    string fullUrl = _httpclient.BaseAddress + path;

        //    // HARD LOGGING
        //    Console.WriteLine("===== UIDAI OTP REQUEST =====");
        //    Console.WriteLine("URL:");
        //    Console.WriteLine(fullUrl);
        //    Console.WriteLine("SIGNED XML:");
        //    Console.WriteLine(signedxml);
        //    Console.WriteLine("===== END REQUEST =====");

        //    using var content = new StringContent(signedxml, Encoding.UTF8, "application/xml");

        //    HttpResponseMessage response = await _httpclient.PostAsync(path, content);

        //    Console.WriteLine("===== UIDAI OTP RESPONSE =====");
        //    Console.WriteLine("HTTP STATUS: " + (int)response.StatusCode);
        //    //Console.WriteLine(responseBody);
        //    Console.WriteLine("===== END RESPONSE =====");

        //    return await response.Content.ReadAsStringAsync();
        //}

        private OtpGatewayResult ParseResPonse(string responsexml)
        {
            if (string.IsNullOrWhiteSpace(responsexml))
               return Fail("EMPTY_RESPONSE", "UIDAI returned empty response");

            responsexml = responsexml.Trim();

            if (!responsexml.StartsWith("<"))
                return Fail("NON_XML_RESPONSE", responsexml);

            XDocument doc;
            try
            {
                doc = XDocument.Parse(responsexml);
            }
            catch
            {
                return Fail("request rejected", responsexml);
                //ErrorCode = responsexml;
            }

            XElement root = doc.Root!;
            if (root.Name.LocalName != "OtpRes")
                return Fail("INVALID_ROOT", root.Name.LocalName);

            if (root.Attribute("ret")?.Value == "y")
                return new OtpGatewayResult { IsSuccess = true };

            string errorCode =
                root.Attribute("err")?.Value ??
                root.Attribute("actn")?.Value ??
                "UNKNOWN";


            return new OtpGatewayResult
            {
                IsSuccess = false,
                ErrorMessage = responsexml,
                ErrorCode = errorCode

            };
      }
        private static OtpGatewayResult Fail(string code, string message) =>
            new()
            {
                IsSuccess = false,
                ErrorCode = code,
                ErrorMessage = message
            };
        }
}
