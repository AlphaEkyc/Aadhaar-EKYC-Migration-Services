using Aadhaar.EKYC.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.DTOs.Biometric
{
    public sealed class EkycBiometricPidRequestDto
    {
        public string AadhaarNumber { get; init; } = null!;
        public AadhaarIDType AadhaarIDType { get; init; }
        public BiometricType BiometricType { get; init; }

        // public string TransactionId { get; init; } = null!;
        public DateTime TimestampUtc { get; init; }

        // Base64 of full <PidData> XML
        public string PidDataBase64 { get; init; } = null!;

        public string CustomerId { get; init; } = null!;
        public long UserdetailId { get; init; }
        public string? VendorId { get; init; }
        public string? IPAddress { get; init; }
    }
}
