using Aadhaar.EKYC.Application.Common;
using Aadhaar.EKYC.Application.DTOs.Biometric;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Domain.Enums;
using Aadhaar.EKYC.Infrastructure.Builders;
using Aadhaar.EKYC.Infrastructure.Parsers;
using Aadhaar.EKYC.Infrastructure.Services;
using Aadhaar.EKYC.Infrastructure.Options;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;

namespace Aadhaar.EKYC.Infrastructure.Gateways
{
    public class UidaiBiometricGateway : IBiometricGateway
    {
        private readonly AuthXmlBuilder _authBuilder;
        private readonly KycXmlBuilder _kycBuilder;
        private readonly XmlSigningService _signService;
        private readonly UidaiApiService _apiService;
        private readonly UidaiResponseParser _parser;
        private readonly UidaiOptions _options;

        public UidaiBiometricGateway(
            AuthXmlBuilder authBuilder,
            KycXmlBuilder kycBuilder,
            XmlSigningService signService,
            UidaiApiService apiService,
            UidaiResponseParser parser,
            IOptions<UidaiOptions> options)
        {
            _authBuilder = authBuilder;
            _kycBuilder = kycBuilder;
            _signService = signService;
            _apiService = apiService;
            _parser = parser;
            _options = options.Value;
        }

        public async Task<BiometricGatewayResult> sendAsync(BiometricGatewayRequest request)
        {
            Gaurd.AgainstNUllorEmpty(request.AadhaarNumber, nameof(request.AadhaarNumber));
            Gaurd.AgainstNUllorEmpty(request.RdsId, nameof(request.RdsId));
            Gaurd.AgainstNUllorEmpty(request.DeviceProviderId, nameof(request.DeviceProviderId));
            Gaurd.AgainstNUllorEmpty(request.EncryptedSessionKey, nameof(request.EncryptedSessionKey));
            Gaurd.AgainstNUllorEmpty(request.EncryptedPid, nameof(request.EncryptedPid));
            Gaurd.AgainstNUllorEmpty(request.Hmac, nameof(request.Hmac));
            Gaurd.AgainstNUllorEmpty(request.CertificateIdentifier, nameof(request.CertificateIdentifier));

            string bt = request.BiometricType switch
            {
                BiometricType.Iris => "IIR",
                BiometricType.Fingerprint => "FMR,FIR",
                BiometricType.DualFingerprint => "FMR",
                _ => throw new InvalidOperationException("Invalid biometric type")
            };

            string ra = request.BiometricType switch
            {
                BiometricType.Iris => "I",
                BiometricType.Fingerprint => "F",
                BiometricType.DualFingerprint => "F",
                _ => throw new InvalidOperationException("Invalid biometric type")
            };

            var authXmlDoc = _authBuilder.BuildAuthXml(request, bt);

            string signedAuthXml = _signService.SignXml(authXmlDoc);
            if (string.IsNullOrWhiteSpace(signedAuthXml))
                throw new InvalidOperationException("Signing Auth XML failed");

            var kycXml = _kycBuilder.buildKycXml(signedAuthXml, ra);

            string signedKycXml = _signService.SignXml(kycXml);

            string finalxml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" + signedKycXml;

            Console.WriteLine("finalxml" + finalxml);

            if (string.IsNullOrWhiteSpace(finalxml))
                throw new InvalidOperationException("Signing KYC XML failed");

            string responsexml = await _apiService.SendAsyncUidai(finalxml, request.RouteKey);

            Console.WriteLine("*");
            Console.WriteLine("*");
            Console.WriteLine("*");
            Console.WriteLine("*");

            Console.WriteLine("responsexml" + responsexml);

            var result = _parser.ParseResponse(responsexml);

            result.RequestXml = finalxml;
            result.ResponseXml = responsexml;

            return result;
        }
    }
}