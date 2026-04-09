using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ISalesTeamRepository
    {
        List<SalesTeam> GetAll(int? customerId);
        string Insert(SalesTeam model, int? customerId);
        SalesTeam GetById(int id);
        bool Update(SalesTeam model);
        bool Delete(int id);
    }

}
