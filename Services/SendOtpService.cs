using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OTP.Model;
using OTP.Services.Interface;
using System.Text;
using System.Text.Json;

namespace OTP.Services
{
    public class SendOtpService : ISendOtpService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;
        private readonly ISmsService _smsService;
        private readonly ILogger<SendOtpService> _logger;

        public SendOtpService(
            IHttpClientFactory httpClientFactory,
            IConfiguration config,
            IEmailService emailService,
            ISmsService smsService,
            ILogger<SendOtpService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
            _emailService = emailService;
            _smsService = smsService;
            _logger = logger;
        }

        public async Task<(string ResponseCode, string ResponseMsg)> SendOtpAsync(string accountNo)
        {
            _logger.LogInformation("SendOTP started for AccountNo {AccountNo}", accountNo);

            // 1️⃣ Read account details from DB first
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            try
            {
                await conn.OpenAsync(); // <-- check if this line succeeds
                _logger.LogInformation("Database connection opened successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to open database connection");
                return ("02", "Database connection failed");
            }

            var account = await conn.QueryFirstOrDefaultAsync<SubscriptionAccounts>(
                @"SELECT AccountNo, PhoneNo, EmailAddr 
      FROM SubscriptionAccounts 
      WHERE AccountNo = @AccountNo",
                new { AccountNo = accountNo });


            if (account == null)
            {
                _logger.LogWarning("Account not found: {AccountNo}", accountNo);
                return ("01", "Account not found");
            }

            // 2️⃣ Call external OTP API with full payload
            var client = _httpClientFactory.CreateClient();

            var payload = new
            {
                AccountNo = account.AccountNo,
                PhoneNo = account.PhoneNo,
                EmailAddr = account.EmailAddr
            };

            var response = await client.PostAsync(
                _config["OtpApi:GenerateUrl"],
                new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            );

            var responseBody = await response.Content.ReadAsStringAsync();
            _logger.LogInformation("OTP API Response: {Response}", responseBody);

            var json = JsonDocument.Parse(responseBody);

            if (!json.RootElement.TryGetProperty("ResponseResult", out var otpProp))
            {
                _logger.LogWarning("OTP not generated for AccountNo {AccountNo}", accountNo);
                return ("99", "OTP generation failed");
            }

            string otp = otpProp.GetString();

            string message = $"Please approve with OTP: {otp} or call 0201 277 2490 for further clarification.";

            // 3️⃣ Send Email
            try
            {
                await _emailService.SendEmailAsync(
                    account.EmailAddr,
                    "OTP Notification",
                    $"<p>{message}</p>");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email sending failed for {Email}", account.EmailAddr);
            }

            // 4️⃣ Send SMS
            try
            {
                await _smsService.SendSmsAsync(account.PhoneNo, message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SMS sending failed for {Phone}", account.PhoneNo);
            }

            return ("00", "OK");
        }

    }
}
