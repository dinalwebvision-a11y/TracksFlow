using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IAccountModuleReportRepository
    {
        List<AccountModuleReport> GetDailyProfitLoss(int customerId, DateTime? fromDate, DateTime? toDate);
        List<TypeModel> GetIncomeTypes(int customerId);
        List<IncomeReportVM> GetIncomeReport(int customerId, DateTime? fromDate, DateTime? toDate, int? typeId);     
        List<TypeModel> GetExpenseTypes(int customerId);
        List<IncomeReportVM> GetExpenseReport(int customerId, DateTime? fromDate, DateTime? toDate, int? typeId);
    }
}
