using Aadhaar.EKYC.Domain.Enums;

using Aadhaar.EKYC.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.DTOs.Biometric
{
    public class EkycBiometricRequestDto
    {
        public string AadhaarNumber { get; init; } = null!;

        public AadhaarIDType AadhaarIDType { get; init; }

        public BiometricType BiometricType { get; init; }

        //public string TransactionId { get; init; }

        public string TimestampUtc { get; init; }

        public string? RdsId { get; init; }

        public string? RdsVersion { get; init; }

        public string? DpId { get; init; }

        public string? Dc { get; init; }

        public string? Mi { get; init; }

        public string? Mc { get; init; }


        public string? EncryptedSessionkey { get; init; }

        public string? EncryptedPid { get; init; }

        public string? Hmac { get; init; }

        public string? Ci { get; init; }

        public string CustomerId { get; init; } = null!;

        public long UserdetailId { get; init; }

        public string? vendorId { get; init; }

        public string? IPAddress { get; init; }

    }
}
