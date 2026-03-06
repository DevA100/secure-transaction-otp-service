using Microsoft.AspNetCore.Mvc;
using OTP.Model;
using OTP.Services.Interface;

namespace OTP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SendOTPController : ControllerBase
    {
        private readonly ISendOtpService _service;

        public SendOTPController(ISendOtpService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> SendOTP([FromBody] SendOtpByAccountRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.AccountNo))
            {
                return BadRequest(new
                {
                    ResponseCode = "01",
                    ResponseMsg = "AccountNo is required"
                });
            }

            var result = await _service.SendOtpAsync(request.AccountNo);

            return Ok(new
            {
                ResponseCode = result.ResponseCode,
                ResponseMsg = result.ResponseMsg
            });
        }
    }
}
