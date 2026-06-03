using System;
using System.Globalization;

namespace Aadhaar.EKYC.Infrastructure.Crypto.Helper
{
    public static class UidaiTimestampParser
    {
        public static DateTime? Parse(string? ts)
        {
            if (string.IsNullOrWhiteSpace(ts))
                return null;

            // UIDAI format: yyyyMMddHHmmss
            if (DateTime.TryParseExact(
                ts,
                "yyyyMMddHHmmss",
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal,
                out DateTime parsed))
            {
                return parsed;
            }

            return null;
        }
    }
}
