namespace WEBIXAProduct.Models
{
    public class Partner
    {
        public int PartnerID { get; set; }
        public string PartnerName { get; set; }
        public string MobileNumber { get; set; }
        public string EmailID { get; set; }
        public DateTime? DOB { get; set; }
        public string HomeAddress { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public string IFSCCode { get; set; }
        public string AdharNumber { get; set; }
        public string PanNumber { get; set; }
        public string Password { get; set; }

        public float PartnerPer { get; set; }
        public DateTime CreateDate { get; set; }
        public bool IsDeleted { get; set; }
    }

}
