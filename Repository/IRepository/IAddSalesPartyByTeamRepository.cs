using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IAddSalesPartyByTeamRepository
    {
        bool Insert(SalesParty model);
        int GetCustomerIdByTeam(int teamId);
        // List<SalesParty> GetPartyByUser(string username);
    }
}
