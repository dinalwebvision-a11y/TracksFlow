using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IPaymentTeamRepository
    {
        List<PaymentTeam> GetAll(int? customerId);
        string Insert(PaymentTeam model, int? customerId);
        PaymentTeam GetById(int id);
        bool Update(PaymentTeam model, int customerId);
        bool Delete(int id);
    }
}
