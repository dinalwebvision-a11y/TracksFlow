using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ISalesPartyRepository
    {
        List<SalesParty> GetAll();
        List<SalesParty> GetByCustomer(int customerId);

        List<SalesParty> GetByTeamCustomer(int customerId);
        int GetCustomerIdByTeam(int teamId);
        SalesParty GetById(int id);
        bool Insert(SalesParty model);
        bool Update(SalesParty model);
        bool Delete(int id);
    }

}
