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
    public class CustomerPageVM
    {
        public Customer Customer { get; set; }
        public List<Customer> CustomerList { get; set; }
        public List<Module> ModuleList { get; set; }   // NEW

    }

    public class Topup
    {
        public int TopupID { get; set; }

        public DateTime TopupDate { get; set; } = DateTime.Now;

        public int CustomerID { get; set; }

        public int ModuleID { get; set; }

        public string TopupType { get; set; }   // "Monthly" / "Yearly"

        public DateTime ExpiredDate { get; set; }

        public string OrderID { get; set; }

        public string TransactionID { get; set; }

        public DateTime CreateDate { get; set; } = DateTime.Now;

        public string IPAddress { get; set; }
    }


    public class State
    {
        public int StateID { get; set; }
        public string StateName { get; set; }
    }
    public class PaymentsVM
    {
        public string razorpay_payment_id { get; set; }
        public string razorpay_order_id { get; set; }
        public string razorpay_signature { get; set; }

        public int moduleId { get; set; }
        public List<int> moduleIds { get; set; }

        public string plan { get; set; }
    }

    public class MultiOrderRequest
    {
        public List<int> moduleIds { get; set; }
        public string plan { get; set; }
    }

}
