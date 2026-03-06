using OTP.Data;

using OTP.DTO.Response_Models;
using OTP.Services.Interface;
using Microsoft.EntityFrameworkCore;

namespace OTP.Services
{
    public class AccountService : IAccountService
    {
        private readonly EazybankContext _context;
        private readonly ILogger<AccountService> _logger;

        public AccountService(EazybankContext context, ILogger<AccountService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<List<ViewAccountDetailsResponse>>> GetAccountDetailsByBVNAsync(string bvn)
        {
            try
            {
                _logger.LogInformation("Fetching account details for BVN: {BVN}", bvn);

                var customer = await _context.VwCusMaster
                    .FirstOrDefaultAsync(x => x.BvnNo == bvn);

                if (customer == null)
                {
                    _logger.LogWarning("Customer not found for BVN: {BVN}", bvn);
                    return new ApiResponse<List<ViewAccountDetailsResponse>>
                    {
                        ResponseCode = "01",
                        ResponseResult = null
                    };
                }

                var accounts = await _context.VwAccMasterRelationship
                    .Where(x => x.CusID == customer.CusID)
                    .ToListAsync();

                if (!accounts.Any())
                {
                    _logger.LogWarning("No accounts found for CustomerId: {CusID}", customer.CusID);
                    return new ApiResponse<List<ViewAccountDetailsResponse>>
                    {
                        ResponseCode = "01",
                        ResponseResult = null
                    };
                }

                var accountNos = accounts.Select(a => a.AccountNo).ToList();

                var smsList = await _context.AcctSMSNos
                    .Where(x => accountNos.Contains(x.AccountNo))
                    .ToListAsync();

                var emailList = await _context.AcctEmailAddr
                    .Where(x => accountNos.Contains(x.AccountNo))
                    .ToListAsync();

                var result = new List<ViewAccountDetailsResponse>();

                foreach (var acc in accounts)
                {
                    var sms = smsList.FirstOrDefault(x => x.AccountNo == acc.AccountNo);
                    var email = emailList.FirstOrDefault(x => x.AccountNo == acc.AccountNo);

                    result.Add(new ViewAccountDetailsResponse
                    {
                        AccountNumber = acc.AccountNo,
                        AccountName = acc.AccountDesc,
                        BranchSolid = acc.BranchCode,
                        BranchName = acc.BranchName,
                        CustomerId = acc.CusID,
                        Email = email?.EmailAddr ?? "",
                        MainAddress = email?.EmailAddr ?? "",
                        MainCity = acc.CustomerDespatchCity,
                        MainState = customer.StateName,
                        MainCountry = customer.CountryName,
                        AccountOfficerCode = acc.UnitPosCode,
                        AccountOfficerName = acc.AccountOfficer,
                        MainPhone = sms?.SMSNo ?? "",
                        AlternatePhone = sms?.SMSNo ?? "",
                        BankAccountType = acc.ProdCatDesc,
                        OpeningDate = acc.PostingDateAdded,
                        BVN = customer.BvnNo,
                        DOB = DateTime.Now,
                        AccountStatus = Convert.ToInt16(acc.AccountStatus),
                        SchmCode = "",
                        Gender = customer.GenderDesc,
                        ProdCode = acc.ProdCode,
                        ProdName = acc.ProdName
                    });
                }

                _logger.LogInformation("Successfully fetched account details for BVN: {BVN}", bvn);

                return new ApiResponse<List<ViewAccountDetailsResponse>>
                {
                    ResponseCode = "00",
                    ResponseResult = result
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching account details for BVN: {BVN}", bvn);

                return new ApiResponse<List<ViewAccountDetailsResponse>>
                {
                    ResponseCode = "99",
                    ResponseResult = null
                };
            }
        }
    }

}
