namespace WEBIXAProduct.Models
{
    public class ChartDataVM
    {
        public List<string> Labels { get; set; }
        public List<decimal> Values { get; set; }
    }

    public class SalesChartVM
    {
        public ChartDataVM TargetVsAchieved { get; set; }
        public ChartDataVM TeamContribution { get; set; }
        public ChartDataVM PartyContribution { get; set; }

        public decimal TotalTarget { get; set; }
        public decimal TotalAchieved { get; set; }
        public decimal TotalSales { get; set; }

        //----------Payment
        public PaymentDataVM TargetVsAchievedPayment { get; set; }
        public PaymentDataVM TeamContributionPayment { get; set; }
        public PaymentDataVM PartyContributionPayment { get; set; }

        public decimal TotalTargetPayment { get; set; }
        public decimal TotalAchievedPayment { get; set; }
        public decimal TotalSalesPayment { get; set; }

        // Accounting

        public AccountentryVM IncomeVsExpense { get; set; }
        public AccountentryVM IncomeCategory { get; set; }
        public AccountentryVM ExpenseCategory { get; set; }

        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }


    }


    public class PaymentDataVM
    {
        public List<string> Labels { get; set; }
        public List<decimal> Values { get; set; }
    }

    public class AccountentryVM
    {
        public List<string> Labels { get; set; }
        public List<decimal> Values { get; set; }
    }


}
