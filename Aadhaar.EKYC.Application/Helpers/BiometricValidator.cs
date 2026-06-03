using Aadhaar.EKYC.Application.DTOs.Biometric;
using System;

namespace Aadhaar.EKYC.Application.Helpers
{
    public static class BiometricValidator
    {
        public static void Validate(EkycBiometricRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.RdsId) ||
                string.IsNullOrWhiteSpace(request.RdsVersion) ||
                string.IsNullOrWhiteSpace(request.DpId) ||
                string.IsNullOrWhiteSpace(request.Dc) ||
                string.IsNullOrWhiteSpace(request.Mi) ||
                string.IsNullOrWhiteSpace(request.Mc) ||
                string.IsNullOrWhiteSpace(request.Ci))
            {
                throw new ArgumentException("Device metadata missing");
            }

            if (string.IsNullOrEmpty(request.EncryptedPid) ||
                string.IsNullOrEmpty(request.EncryptedSessionkey) ||
                string.IsNullOrEmpty(request.Hmac))
            {
                throw new ArgumentException("Biometric device data missing");
            }
        }
    }
}