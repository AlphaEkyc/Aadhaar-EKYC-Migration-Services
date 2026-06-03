using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.DTOs.OTP
{
    public class OtpGatewayResult
    {
        public bool IsSuccess { get; init; }
        public string? ErrorCode { get; init; }
        public string? ErrorMessage { get; init; }

        public string? RequestXml { get; set; }
        public string? ResponseXml { get; set; }
    }
}
