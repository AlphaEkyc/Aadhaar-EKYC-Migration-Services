using Aadhaar.EKYC.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.DTOs.OTP
{
    public class OtpVerifyGatewayRequest
    {
        public string? AadhaarNumber { get; set; }
        public string? TransactionId { get; set; }
        public string? Otp { get; set; }
        public string? RouteKey { get; set; }
        public AadhaarIDType AadhaarIDType { get; set; }
        public string OriginalOtpTs { get; set; } = default!;
    }
}
