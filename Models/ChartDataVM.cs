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

        public decimal CurrentMonthTotalIncome { get; set; }

        public decimal CurrentMonthTotalExpense { get; set; }

        // Payment module 

        public decimal TodayPayment { get; set; }
        public decimal ThisMonthPaymentTarget { get; set; }
        public decimal ThisMonthPayment { get; set; }
        public decimal TargetPaymentAchievedPercent { get; set; }


        // ✅ New Daily Rituals properties
        public List<DRSummaryTeamVM> DailyRituals { get; set; }
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int PendingTasks { get; set; }
        public int AvgEffectiveness { get; set; }

        // Box show

        public decimal CurrentTotalSales { get; set; }
        public decimal CurrentMonthProfit { get; set; }
        public decimal TotalCollection { get; set; }

        public decimal TodaySales { get; set; }
        public decimal ThisMonthTarget { get; set; }
        public decimal ThisMonthSales { get; set; }
        public decimal TargetAchievedPercent { get; set; }

        // Rituals Chart
        public List<TeamRitualChartVM> TeamRituals { get; set; }


    }

    public class TeamRitualChartVM
    {
        public int TeamID { get; set; }
        public string TeamName { get; set; }
        public DateTime LogDate { get; set; }
        public int Effectivness { get; set; }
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

    public class DRSummaryTeamVM
    {
        public int LogID { get; set; }
        public DateTime LogDate { get; set; }
        public int TeamID { get; set; }
        public int TotalTask { get; set; }
        public int PendingTask { get; set; }
        public int CompletedTask { get; set; }
        public int Effectivness { get; set; }
    }


}
