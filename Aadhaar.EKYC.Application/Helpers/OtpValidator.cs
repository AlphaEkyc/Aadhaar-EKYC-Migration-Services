using Aadhaar.EKYC.Application.DTOs.OTP;
using Aadhaar.EKYC.Application.Common;

namespace Aadhaar.EKYC.Application.Helpers
{
    public static class OtpValidator
    {
        public static void ValidateRequest(EkycOtpRequestDto request)
        {
            Gaurd.AgainstNull(request, nameof(request));
            Gaurd.AgainstNUllorEmpty(request.AadhaarNumber, nameof(request.AadhaarNumber));
            Gaurd.AgainstNUllorEmpty(request.CustomerId, nameof(request.CustomerId));
        }

        public static void ValidateVerify(EkycVerifyOtpRequestDto request)
        {
            Gaurd.AgainstNull(request, nameof(request));
            Gaurd.AgainstNUllorEmpty(request.AadhaarNumber, nameof(request.AadhaarNumber));
            Gaurd.AgainstNUllorEmpty(request.TransactionId, nameof(request.TransactionId));
            Gaurd.AgainstNUllorEmpty(request.Otp, nameof(request.Otp));
        }
    }
}