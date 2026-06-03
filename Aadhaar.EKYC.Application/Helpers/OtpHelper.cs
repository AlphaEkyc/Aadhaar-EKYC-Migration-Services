using Aadhaar.EKYC.Domain.Enums;

namespace Aadhaar.EKYC.Application.Helpers
{
    public static class OtpHelper
    {
        public static string GenerateRouteKey(AadhaarIDType type, string aadhaar)
        {
            return "O" + (type == AadhaarIDType.Aadhaar
                ? aadhaar.Substring(0, 2)
                : "00");
        }

        public static string GenerateVerifyRouteKey(AadhaarIDType type, string aadhaar)
        {
            return "A" + (type == AadhaarIDType.Aadhaar
                ? aadhaar.Substring(0, 2)
                : "00");
        }
    }
}