using Aadhaar.EKYC.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.DTOs.Biometric
{
    public class BiometricGatewayResult
    {

        public bool IsSuccess { get; set; }

        public string? ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }

        public string? UidaiResponseCode { get; set; }
        public DateTime? UidaiResponseTimestamp { get; set; }

        public string? AadhaarNumber { get; set; }
        public string? Name { get; set; }
        public string? Dob { get; set; }
        public string? Gender { get; set; }

        public string? UIDToken { get; set; }

        public string? OriginalOtpTs { get; set; }

        public string? DecryptedData { get; set; }
        public string? RequestXml { get; set; }

        public string? ResponseXml { get; set; }


        public string? Phone { get; set; }
        public string? Email { get; set; }

        public string? CareOfPerson { get; set; }
        public string? Landmark { get; set; }
        public string? House { get; set; }
        public string? Street { get; set; }
        public string? Locality { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public string? SubDistrict { get; set; }
        public string? PostOfficeName { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? PinCode { get; set; }

        public string? FullAddress { get; set; }
        public string? ekycDoneBy { get; set; }
        public string? PhotoBase64 { get; set; }

        public string? AadhaarPrint { get; set; }

        public string? TimeToLive { get; set; }

    }
}

