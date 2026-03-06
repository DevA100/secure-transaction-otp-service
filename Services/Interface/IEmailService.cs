using System.Threading.Tasks;

namespace OTP.Services.Interface
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string htmlContent);
    }
}
