using System;
using System.Collections.Generic;
using System.Text;
using Aadhaar.EKYC.Application.DTOs.Biometric;
namespace Aadhaar.EKYC.Application.Interfaces
{
    public interface IBiometricGateway
    {
        Task<BiometricGatewayResult> sendAsync(BiometricGatewayRequest request);

    }
}
