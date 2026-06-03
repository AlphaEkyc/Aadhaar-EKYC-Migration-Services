using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Infrastructure.Helper
{
    public static class IndianTimeHelper
    {

        public static string GetIndianTimestamp()
        {
            TimeZoneInfo indiaZone;

            if (OperatingSystem.IsWindows())
            {
                indiaZone =
                    TimeZoneInfo.FindSystemTimeZoneById(
                        "India Standard Time");
            }
            else
            {
                indiaZone =
                    TimeZoneInfo.FindSystemTimeZoneById(
                        "Asia/Kolkata");
            }

            DateTime indiaTime =
                TimeZoneInfo.ConvertTimeFromUtc(
                    DateTime.UtcNow,
                    indiaZone);

            return indiaTime.ToString(
                "yyyy-MM-ddTHH:mm:ss");
        }
    }
}
