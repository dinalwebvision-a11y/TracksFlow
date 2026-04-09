namespace WEBIXAProduct.Models
{
    public class PaymentTeam
    {
        public string TeamType { get; set; }
        public int TeamID { get; set; }
        public string UserName { get; set; }
        public string UserPassword { get; set; }
        public string TeamName { get; set; }
        public string MobileNumber { get; set; }
        public string EmailID { get; set; }
        public DateTime? DOB { get; set; }
        public decimal? CommPer { get; set; }
        public string HomeAddress { get; set; }
        public string AdharNumber { get; set; }
        public string PanNumber { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public string IFSCCode { get; set; }
        public int? CustomerID { get; set; }
        public bool IsTestingID { get; set; }
        public bool IsDeleted { get; set; }
    }
}
