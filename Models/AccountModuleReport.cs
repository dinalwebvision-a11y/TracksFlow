namespace WEBIXAProduct.Models
{
    public class AccountModuleReport
    {
        public DateTime Date { get; set; }
        public decimal Profit { get; set; }
        public decimal Loss { get; set; }
        public decimal NetProfit { get; set; }

    }
    public class IncomeReportVM
    {
        public string TypeName { get; set; }
        public decimal TotalIncome { get; set; }
        public DateTime LogDate { get; set; }
    }

}
