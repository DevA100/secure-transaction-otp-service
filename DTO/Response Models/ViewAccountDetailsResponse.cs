namespace OTP.DTO.Response_Models
{
    public class ViewAccountDetailsResponse
    {
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public string BranchSolid { get; set; }
        public string BranchName { get; set; }
        public int CustomerId { get; set; }
        public string Email { get; set; }
        public string MainAddress { get; set; }
        public string MainCity { get; set; }
        public string MainState { get; set; }
        public string MainCountry { get; set; }
        public string AccountOfficerCode { get; set; }
        public string AccountOfficerName { get; set; }
        public string MainPhone { get; set; }
        public string AlternatePhone { get; set; }
        public string BankAccountType { get; set; }
        public DateTime OpeningDate { get; set; }
        public string BVN { get; set; }
        public DateTime DOB { get; set; }
        public short AccountStatus { get; set; }
        public string SchmCode { get; set; }
        public string Gender { get; set; }
        public string ProdCode { get; set; }
        public string ProdName { get; set; }
    }
}
