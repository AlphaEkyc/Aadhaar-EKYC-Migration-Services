using Aadhaar.EKYC.Application;
using Aadhaar.EKYC.Application.DTOs.OTP;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Infrastructure.Options;
using Microsoft.AspNetCore.Mvc;

namespace Aadhaar.EKYC.ApiService.Controllers
{
    [ApiController]
    [Route("api/otp")]
    public class OtpController(IEkycOtpService _service) : Controller
    {
        [HttpPost("request")]
        public async Task<IActionResult> RequestOtp([FromBody] EkycOtpRequestDto request)
        {
            if (request == null)
                return BadRequest("Invalid request body");

            

            var response = await _service.RequestOtpAsync(request);
            return Ok(response);
        }
    }
}
