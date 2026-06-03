using Aadhaar.EKYC.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.DTOs.Biometric
{
    public class BiometricGatewayResult
    {

        public bool IsSuccess { get; init; }

        public string? ErrorCode { get; init; }
        public string? ErrorMessage { get; init; }

        public string? UidaiResponseCode { get; init; }
        public DateTime? UidaiResponseTimestamp { get; init; }

        public string? AadhaarNumber { get; init; }
        public string? Name { get; init; }
        public string? Dob { get; init; }
        public string? Gender { get; init; }

        public string? RequestXml { get; set; }

        public string? ResponseXml { get; set; }


    }
}
