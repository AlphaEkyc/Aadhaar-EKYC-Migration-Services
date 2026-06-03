using Microsoft.AspNetCore.Mvc;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Application.DTOs.Biometric;
namespace Aadhaar.EKYC.ApiService.Controllers
{

    [ApiController]
    [Route("api/biometric")]
    public class BiometricEkycController : Controller
    {
        private readonly  IBiometricEkycService _service;
        
        public BiometricEkycController(IBiometricEkycService service)
        {
            _service = service;
        }

        [HttpPost("Biometricrequest")]
        public async Task<IActionResult> ProcessBiometricAsync([FromBody]EkycBiometricRequestDto request)
        {
            if (!ModelState.IsValid)
            
                return BadRequest(ModelState);
            

            EkycBiometricResponseDto resp = await _service.ProcessAsync(request);

            if(resp.Status == "Failed")
                return BadRequest(resp);
            

            return Ok(resp);
        }

        
        public IActionResult Index()
        {
            return View();
        }
    }
}
