using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OTP.Services.Interface;

namespace OTP.Controllers
{
    [Authorize]
    public class AccountDetailsController : ControllerBase
    {
        private readonly IAccountService _service;
        private readonly ILogger<AccountDetailsController> _logger;

        public AccountDetailsController(IAccountService service, ILogger<AccountDetailsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// GET: /api/GetAccountDetailsByCustomerBvnNo?bvnNo=12345678901
        /// </summary>
        [HttpGet("GetAccountDetailsByCustomerBvnNo")]
        public async Task<IActionResult> GetAccountDetailsByCustomerBvnNo([FromQuery] string bvnNo)
        {
            if (string.IsNullOrWhiteSpace(bvnNo))
            {
                return BadRequest(new
                {
                    ResponseCode = "01",
                    ResponseResult = "BVN is required"
                });
            }

            _logger.LogInformation("Fetching account details for BVN: {BVN}", bvnNo);

            var response = await _service.GetAccountDetailsByBVNAsync(bvnNo);

            if (response.ResponseCode != "00")
            {
                _logger.LogWarning("No record found for BVN: {BVN}", bvnNo);
                return NotFound(response);
            }

            return Ok(response);
        }
    }

}
