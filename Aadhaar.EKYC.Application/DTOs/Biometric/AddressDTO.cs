using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.DTOs.Biometric
{
    public class AddressDTO
    {
        public string? CareOf { get; init; }

        public string? House { get; init; }

        public string? street { get; init; }

        public string? Locality { get; init; }

        public string? District { get; init; }

        public string? State { get; init; }

        public string? Pincode { get; init; }

        public string? Country { get; init; }
    }
}
