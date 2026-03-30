namespace WEBIXAProduct.Models
{
    public class SalesParty
    {
        public int PartyID { get; set; }
        public int CustomerID { get; set; }
        public string CreatedBy { get; set; }

        public string PartyName { get; set; }
        public string MobileNumber { get; set; }
        public string EmailID { get; set; }
        public string CompanyName { get; set; }
        public string GSTNumber { get; set; }
        public DateTime? DOB { get; set; }
        public string OfficeAddress { get; set; }

        public decimal? TotalBusiness { get; set; }
        public decimal? TotalOutstanding { get; set; }
        public decimal? TotalBalance { get; set; }

        public bool IsDisable { get; set; }
    }

}
