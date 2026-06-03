using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Infrastructure.Options
{
    public class UidaiOptions
    {
        public string KUACode { get; init; } = default!;
        public string SUBKUACode { get; init; } = default!;
        public string LicenseKey { get; init; } = default!;
        public string TerminalId { get; init; } = default!;
        public bool UseHsm { get; init; }

        public string PfxPath { get; set; } = null!;
        public string PfxPassword { get; set; } = null!;

        public string? SigninCertificatePath { get; init; }

        public string? SigninCertificatepwd { get; init; }
        public string UseProxyEndPoint { get; init; } = default!;

        public string DirectEndPoint { get; init; } = default!;

        public bool UseProxy { get; init; } = default!;
    }
}
