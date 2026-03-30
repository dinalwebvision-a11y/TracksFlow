using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ITeamPanelRepository
    {
        SalesTeam Login(string mobileNumber, string password);
        SalesTeam PaymentTeamLogin(string mobileNumber, string password);
    }
}
