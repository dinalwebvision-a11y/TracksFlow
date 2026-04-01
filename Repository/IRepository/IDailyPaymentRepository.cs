using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IDailyPaymentRepository
    {

        bool Insert(PaymentLog model);
        List<PaymentLog> GetAll();
        PaymentVM GetCurrentMonthTarget(int teamId);
    }
}
