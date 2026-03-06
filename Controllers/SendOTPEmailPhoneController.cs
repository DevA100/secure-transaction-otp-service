using Microsoft.AspNetCore.Mvc;
using OTP.Model;
using OTP.Services.Interface;
using System.Threading.Tasks;

namespace OTP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SendOTPEmailPhoneController : ControllerBase
    {
        private readonly IOtpNotificationService _otpService;

        public SendOTPEmailPhoneController(IOtpNotificationService otpService)
        {
            _otpService = otpService;
        }

        [HttpPost]
        public async Task<IActionResult> SendOTPEmailPhone([FromBody] SendOtpRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.AccountNo) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Phone))
            {
                return BadRequest(new
                {
                    ResponseCode = "01",
                    ResponseMsg = "AccountNo, Email, and Phone are required"
                });

            }

            try
            {
                await _otpService.SendOtpAsync(request.AccountNo, request.Email, request.Phone);
                return Ok(new
                {
                    ResponseCode = "00",
                    ResponseMsg = "OK"
                });

            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new
                {
                    ResponseCode = "99",
                    ResponseMsg = "Internal server error"
                });

            }
        }
    }
}
