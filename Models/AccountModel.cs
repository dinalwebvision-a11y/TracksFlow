namespace WEBIXAProduct.Models
{
    public class AccountModel
    {
        public int LogID { get; set; }
        public DateTime LogDate { get; set; }
        public int CustomerID { get; set; }
        public int TypeID { get; set; }
        public decimal Amount { get; set; }
        public string Remarks { get; set; }
    }
    public class AccountVM
    {
        public AccountModel Account { get; set; }
        public List<AccountModel> AccountList { get; set; }
        public List<TypeModel> TypeList { get; set; }
    }

}
