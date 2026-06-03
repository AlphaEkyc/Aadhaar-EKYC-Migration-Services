using Aadhaar.EKYC.Application.DTOs.Biometric;
using Aadhaar.EKYC.Application.Interfaces;
using Aadhaar.EKYC.Infrastructure.Parsers;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace Aadhaar.EKYC.ApiService.Controllers
{
    [ApiController]
    [Route("api/biometric")]
    public class BiometricEkycController : Controller
    {
        private readonly IBiometricEkycService _service;
        private readonly PidDataParser _pidParser;

        public BiometricEkycController(
            IBiometricEkycService service,
            PidDataParser pidParser)
        {
            _service = service;
            _pidParser = pidParser;
        }

        [HttpPost("Biometricrequest")]
        public async Task<IActionResult> ProcessBiometricAsync([FromBody] EkycBiometricPidRequestDto request)
        {
            
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                string pidXml = Encoding.UTF8.GetString(
                    Convert.FromBase64String(request.PidDataBase64)
                );

                // ✅ USE PARSER
                ParsedPidData pid = _pidParser.ParsePidData(pidXml);

                EkycBiometricRequestDto internalRequest = new EkycBiometricRequestDto
                {
                    AadhaarNumber = request.AadhaarNumber,
                    AadhaarIDType = request.AadhaarIDType,
                    BiometricType = request.BiometricType,

                    RdsId = pid.RdsId,
                    RdsVersion = pid.RdsVersion,
                    DpId = pid.DpId,
                    Dc = pid.Dc,
                    Mi = pid.Mi,
                    Mc = pid.Mc,
                    TimestampUtc = pid.PidTimestamp,
                    EncryptedSessionkey = pid.EncryptedSessionKey,
                    EncryptedPid = pid.EncryptedPid,
                    Hmac = pid.Hmac,
                    Ci = pid.Ci,

                    CustomerId = request.CustomerId,
                    UserdetailId = request.UserdetailId,
                    vendorId = request.VendorId,
                    IPAddress = request.IPAddress,
                };

                var resp = await _service.ProcessAsync(internalRequest);

                if (resp.Status == "FAILED")
                    return BadRequest(resp);

                return Ok(resp);
            

            }

        [HttpPost("encode-pid")]
        [Consumes("text/xml")]
        public async Task<IActionResult> EncodePidData()
        {
            using var reader = new StreamReader(Request.Body);
            string pidDataXml = await reader.ReadToEndAsync();

            if (string.IsNullOrWhiteSpace(pidDataXml))
                return BadRequest("PidData XML is empty");

            string base64 = Convert.ToBase64String(
                Encoding.UTF8.GetBytes(pidDataXml)
            );

            return Ok(base64);
        }
    }
}