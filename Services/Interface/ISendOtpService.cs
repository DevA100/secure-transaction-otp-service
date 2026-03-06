namespace OTP.Services.Interface
{
    public interface ISendOtpService
    {
        Task<(string ResponseCode, string ResponseMsg)> SendOtpAsync(string accountNo);

    }
}
