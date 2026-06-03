using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.DTOs.Biometric
{
    public class EkycBiometricResponseDto
    {
        public string? Status { get; init; }

        public string? Message { get; init; }

        public string? ErrorMessage { get; init; }

        public string? TransactionId { get; init; }

        public BiometricDataDto? Data { get; init; }

       
    }
}
