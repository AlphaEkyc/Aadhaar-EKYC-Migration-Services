using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Infrastructure.Options
{
    public class UidaiOptions
    {
        //public string KUACode { get; init; } = default!;
        //public string SUBKUACode { get; init; } = default!;
        //public string LicenseKey { get; init; } = default!;
        //public string TerminalId { get; init; } = default!;
        //public bool UseHsm { get; init; }

        //public string PfxPath { get; set; } = null!;
        //public string PfxPassword { get; set; } = null!;

        //public string? SigninCertificatePath { get; init; }

        //public string? SigninCertificatepwd { get; init; }
        //public string UseProxyEndPoint { get; init; } = default!;

        //public string DirectEndPoint { get; init; } = default!;

        //public bool UseProxy { get; init; } = default!;
        //public string? UidaiCertPath { get; set; }
        public string KUACode { get; init; } = default!;
        public string SUBKUACode { get; init; } = default!;
        public string LicenseKey { get; init; } = default!;

        public string TerminalId { get; init; } = default!;
        public string DirectEndPoint { get; init; } = default!;
        public string UseProxyEndPoint { get; init; } = default!;
        public bool UseProxy { get; init; }
        public string SigninCertificatePath { get; init; } = default!;
        public string SigninCertificatepwd { get; init; } = default!;
        public string UidaiCertPath { get; init; } = default!;
        public string? EncCertificatePath { get; set; }
        public string? EncCertificatePass { get; set; }
        public string? LicenseKeyAUA { get; set; }
        public string? LicenseKeyKUA { get; set; }
        public bool UseHsm { get; init; }

    }
}
