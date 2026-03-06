using System.Threading.Tasks;

namespace OTP.Services.Interface
{
    public interface IOtpNotificationService
    {
        
        Task SendOtpAsync(string accountNo, string email, string phone);
    }
}
