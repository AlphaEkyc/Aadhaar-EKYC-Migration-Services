using Aadhaar.EKYC.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;


namespace Aadhaar.EKYC.Application.DTOs.Biometric
{
    public class BiometricGatewayRequest
    {

        public string? AadhaarNumber { get; init; }
        public AadhaarIDType AadhaarIDType { get; init; }
        public BiometricType BiometricType { get; init; }

        public string? TransactionId { get; init; }
        public string? TimestampUtc { get; init; }

        public string? CustomerId { get; init; }

        public string? RdsId { get; init; }
        public string? RdsVersion { get; init; }
        public string? DeviceProviderId { get; init; }
        public string? DeviceCode { get; init; }
        public string? ModelId { get; init; }
        public string? MachineCode { get; init; }

        //
        public string? CertificateIdentifier { get; init; }
        public string? EncryptedSessionKey { get; init; }
        public string? EncryptedPid { get; init; }
        public string? Hmac { get; init; }

        public string RouteKey { get; set; } = default!;



        public static BiometricGatewayRequest From(
            Domain.Entities.AadhaarBiometricRequest entity, EkycBiometricRequestDto dto)
        {
            return new BiometricGatewayRequest()
            {
                AadhaarNumber = entity.AadhaarNumber,
                AadhaarIDType = dto.AadhaarIDType,
                BiometricType = entity.BiometricType,
                TransactionId = entity.TransactionId,
                TimestampUtc = dto.TimestampUtc,
                RdsId = dto.RdsId,
                RdsVersion = dto.RdsVersion,
                DeviceProviderId = dto.DpId,
                DeviceCode = dto.Dc,
                ModelId = dto.Mi,
                MachineCode = dto.Mc,
                CustomerId = dto.CustomerId,
                CertificateIdentifier = dto.Ci,
                EncryptedSessionKey = dto.EncryptedSessionkey,
                EncryptedPid = dto.EncryptedPid,
                Hmac = dto.Hmac
            };
        }
    }
}
