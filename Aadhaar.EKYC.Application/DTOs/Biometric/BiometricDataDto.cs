using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.DTOs.Biometric
{
    public class BiometricDataDto
    {

        public string? AadhaarNumber { get; init; }

        public string? Name { get; init; }

        public string? DOB { get; init; }

        public string? Gender { get; init; }

        public string? Phone { get; init; }

        public string? Email { get; init; }

        public AddressDTO Address { get; init; }

        public string? photobase64 { get; init; }

    }
}
