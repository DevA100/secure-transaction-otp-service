namespace OTP.DTO.Response_Models
{
    public class ApiResponse<T>
    {
        public string ResponseCode { get; set; }
        public T ResponseResult { get; set; }
    }
}
