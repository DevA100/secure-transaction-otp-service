using OTP.DTO.Response_Models;

namespace OTP.Services.Interface
{
    public interface IAccountService
    {
        Task<ApiResponse<List<ViewAccountDetailsResponse>>> GetAccountDetailsByBVNAsync(string bvn);
    }
}
