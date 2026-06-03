using Aadhaar.EKYC.Application.DTOs;
using Aadhaar.EKYC.Application.DTOs.OTP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aadhaar.EKYC.Application.Interfaces
{
    public interface IEkycOtpService
    {
        Task<EkycOtpResponseDTO> RequestOtpAsync(EkycOtpRequestDto request);

        Task<EkycVerifyOtpResponseDto> VerifyOtpAsync(EkycVerifyOtpRequestDto request);
    }
}
