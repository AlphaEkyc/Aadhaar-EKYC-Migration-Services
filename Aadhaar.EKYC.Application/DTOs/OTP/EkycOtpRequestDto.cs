using Aadhaar.EKYC.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.DTOs.OTP
{
    public sealed class EkycOtpRequestDto
    {
        public string? AadhaarNumber { get; init; }

        public AadhaarIDType AadhaarIDType { get; init; }

        public string? CustomerId { get; init; }

        public long UserDetailId { get; init; }

        public string? TransactionType { get; init; }

        public string? IPAddress { get; init; }

        public string? consentTYPE { get; init; }


    }
}
