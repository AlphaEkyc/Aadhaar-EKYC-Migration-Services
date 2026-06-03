using Aadhaar.EKYC.Application.DTOs;
using Aadhaar.EKYC.Application.DTOs.OTP;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aadhaar.EKYC.Application.Interfaces
{
    public interface IOtpGateway
    {
        Task<OtpGatewayResult> RequestOtpAsync(OtpGatewayRequest request);
        Task<OtpGatewayResult> VerifyOtpAsync(OtpVerifyGatewayRequest request);
    }
}
