using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ISalesModulereportRepository
    {
        List<Target> GetSalesTeameffectivness(int customerId, int? monthId, int? yearId);
        List<SalesReportVM> GetTeamWiseSales(int customerId, DateTime? fromDate, DateTime? toDate);

        List<PartySalesReportVM> GetPartyWiseSales(int customerId, DateTime? fromDate, DateTime? toDate);
        List<TargetMonthVM> GetTargetMonthWise(int customerId, int? monthId, int? yearId);
        List<MonthSalesVM> GetMonthWiseSales(int customerId, int? month, int? year);
   
    }
}
