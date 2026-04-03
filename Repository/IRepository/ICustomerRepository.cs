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

        // Pring Page 
        List<Module> GetModules();

        void ActivateModule(int customerId, int moduleId, string plan, string orderId, string paymentId, string ipAddress);
        List<int> GetCustomerModules(int customerId);
    }
}
