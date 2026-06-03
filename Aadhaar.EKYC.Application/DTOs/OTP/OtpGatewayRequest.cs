using Aadhaar.EKYC.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.DTOs.OTP
{
    public class OtpGatewayRequest
    {
        public string AadhaarNumber { get; init; } = default!;
        public AadhaarIDType AadhaarIDType { get; init; }
        public string TransactionId { get; init; } = default!;
        public DateTime Timestamp { get; init; }

        public string RouteKey { get; init; }
        public string? OriginalOtpTs { get; set; }

    }
}
