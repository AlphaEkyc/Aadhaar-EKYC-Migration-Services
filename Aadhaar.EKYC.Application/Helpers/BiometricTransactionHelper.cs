using Aadhaar.EKYC.Application.Common;
using Aadhaar.EKYC.Application.DTOs.Biometric;
using System;

namespace Aadhaar.EKYC.Application.Helpers
{
    public static class BiometricTransactionHelper
    {
        public static string GenerateTransactionId()
        {
            return "UKC:" + TransactionIdGenerator.Generate();
        }

        public static string GenerateRouteKey(string aadhaar)
        {
            if (aadhaar.Length < 2)
                throw new ArgumentException("Invalid Aadhaar number");

            return "A" + aadhaar.Substring(0, 2);
        }
    }
}