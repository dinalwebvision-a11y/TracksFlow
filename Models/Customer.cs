namespace WEBIXAProduct.Models
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string MobileNumber { get; set; }
        public string EmailID { get; set; }
        public string CompanyName { get; set; }
        public string OfficeAddress { get; set; }
        public int? StateID { get; set; }

        public string GSTNumber { get; set; }
        public int? ModuleID { get; set; }
        public DateTime? DOB { get; set; }
        public string HomeAddress { get; set; }
        public DateTime RegisterDate { get; set; }
        public DateTime? ExpiredDate { get; set; }
        public string IPAddress { get; set; }
        public int? SponsorID { get; set; }
        public string UserPassword { get; set; }
    }
    public class State
    {
        public int StateID { get; set; }
        public string StateName { get; set; }
    }


}
