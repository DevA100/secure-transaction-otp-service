using Microsoft.Extensions.Logging;
using OTP.Services.Interface;
using System.Text.Json;
using System.Text;

public class OtpNotificationService : IOtpNotificationService
{
    private readonly ILogger<OtpNotificationService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IEmailService _emailService;
    private readonly ISmsService _smsService;
    private readonly IConfiguration _config;

    public OtpNotificationService(
        IHttpClientFactory httpClientFactory,
        IConfiguration config,
        IEmailService emailService,
        ISmsService smsService,
        ILogger<OtpNotificationService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _config = config;
        _emailService = emailService;
        _smsService = smsService;
        _logger = logger;
    }

    public async Task SendOtpAsync(string accountNo, string email, string phone)
    {
        _logger.LogInformation("Starting OTP send for account {AccountNo} to email {Email} and phone {Phone}", accountNo, email, phone);

        var client = _httpClientFactory.CreateClient();
        var payload = new { AccountNo = accountNo, PhoneNo = phone, EmailAddr = email };
        var requestContent = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        try
        {
            var response = await client.PostAsync(_config["OtpApi:GenerateUrl"], requestContent);
            var responseBody = await response.Content.ReadAsStringAsync();

            _logger.LogInformation("OTP API response: {Response}", responseBody);

            var json = JsonDocument.Parse(responseBody);
            if (!json.RootElement.TryGetProperty("ResponseResult", out var otpProp))
            {
                _logger.LogWarning("OTP not found in API response for account {AccountNo}", accountNo);
                return;
            }

            string otp = otpProp.GetString();
            string message = $"Please approve with OTP: {otp} or call 0201 277 2490 for further clarification.";

            try
            {
                _logger.LogInformation("Sending Email to {Email}", email);
                await _emailService.SendEmailAsync(email, "OTP Notification", $"<p>{message}</p>");
                _logger.LogInformation("Email sent successfully to {Email}", email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send Email to {Email}", email);
            }

            try
            {
                _logger.LogInformation("Sending SMS to {Phone}", phone);
                await _smsService.SendSmsAsync(phone, message);
                _logger.LogInformation("SMS sent successfully to {Phone}", phone);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send SMS to {Phone}", phone);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling OTP API for account {AccountNo}", accountNo);
        }
    }
}
