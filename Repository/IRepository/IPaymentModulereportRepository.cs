using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IPaymentModulereportRepository
    {
        List<PaymentReport> GetPaymentReport(int customerId, int? monthId, int? yearId);
        List<PaymentReportVM> GetTeamWisePayment(int customerId, DateTime? fromDate, DateTime? toDate);

        List<PartyPaymentReportVM> GetPartyWisePayment(int customerId, DateTime? fromDate, DateTime? toDate);
        List<PaymentTargetMonthVM> GetTargetMonthWisePayment(int customerId, int? monthId, int? yearId);
        List<MonthPaymentVM> GetMonthWisePayment(int customerId, int? month, int? year);

    }
}
