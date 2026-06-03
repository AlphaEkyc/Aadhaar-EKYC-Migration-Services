using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.DTOs.Biometric
{
    public sealed class ParsedPidData
    {
        public string? EncryptedSessionKey { get; set; }
        public string? Ci { get; set; }
        public string? Hmac { get; set; }
        public string? EncryptedPid { get; set; }

        public string? PidTimestamp { get; set; }

        public string? RdsId { get; set; }
        public string? RdsVersion { get; set; }
        public string? DpId { get; set; }
        public string? Dc { get; set; }
        public string? Mi { get; set; }
        public string? Mc { get; set; }
    }
}

