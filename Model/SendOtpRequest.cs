namespace OTP.Model
{
    public class SendOtpRequest
    {
        public string AccountNo { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}
