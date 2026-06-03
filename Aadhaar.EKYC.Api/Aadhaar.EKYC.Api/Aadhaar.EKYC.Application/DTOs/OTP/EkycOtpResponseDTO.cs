using Aadhaar.EKYC.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.DTOs.OTP
{
    public sealed class EkycOtpResponseDTO
    {

        public string? TransactionId { get; init; }

        public OtpRequestStatus Status { get; init; }

        public string? Message { get; init; }

        public string? ErrorMessage { get; init; }
    }
}
