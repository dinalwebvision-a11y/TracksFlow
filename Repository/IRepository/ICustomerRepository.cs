using Microsoft.AspNetCore.Mvc.Rendering;
using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ICustomerRepository
    {
        bool Register(Customer model);
        List<SelectListItem> GetStates();
        Customer Login(string mobile, string password);
        bool IsMobileExists(string mobile);

        ChartDataVM GetTargetVsAchieved(int customerId);
        ChartDataVM GetTeamContribution(int customerId);
        ChartDataVM GetPartyContribution(int customerId);
        decimal GetTotalTarget(int customerId);
        decimal GetTotalAchieved(int customerId);
        decimal GetTotalSales(int customerId);
        SalesChartVM GetDashboardSummary(int customerId);
        decimal GetTotalSalesAmount(int customerId);
        decimal GetTotalPaymentCollection(int customerId);
        decimal GetTodaySales(int customerId);
        decimal GetThisMonthTarget(int customerId);
        decimal GetThisMonthAchieved(int customerId);

        //---payment -----

        PaymentDataVM GetPaymentTargetVsAchieved(int customerId);
        PaymentDataVM GetPaymentTeamContribution(int customerId);
        PaymentDataVM GetPaymentPartyContribution(int customerid);

        decimal GetTotalPaymentTarget(int customerId);
        decimal GetTotalPaymentAchieved(int customerId);
        decimal GetTotalPaymentSales(int customerId);

        // ----- Accounting 

        AccountentryVM GetIncomeVsExpense(int customerId);
        AccountentryVM GetIncomeCategoryWise(int customerId);
        AccountentryVM GetExpenseCategoryWise(int customerId);
        decimal GetTotalIncome(int customerId);
        decimal GetTotalExpense(int customerId);
        decimal GetCurrentMonthIncome(int customerId);
        decimal GetCurrentMonthExpense(int customerId);

        //payment module 
        decimal GetTodayPayment(int customerId);
        decimal GetThisMonthPaymentTarget(int customerId);
        decimal GetThisMonthTargetAchieved(int customerId);

        List<DRSummaryTeamVM> GetCurrentMonthSummary(int teamId);
        // Pring Page 
        List<Module> GetModules();

        List<ModuleVM> GetModulesWithFeatures();

        void ActivateModule(int customerId, int moduleId, string plan, string orderId, string paymentId, string ipAddress);
        List<int> GetCustomerModules(int customerId);

        // Rituals chart

        List<TeamRitualChartVM> GetTeamDailyRitualChart(int customerId);
    }
}
