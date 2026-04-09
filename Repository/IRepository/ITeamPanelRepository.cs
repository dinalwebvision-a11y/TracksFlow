using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ITeamPanelRepository
    {
        SalesTeam Login(string mobileNumber, string password);
        SalesTeam PaymentTeamLogin(string mobileNumber, string password);
        ChartVM GetTeamMonthlyTargetVsAchieved(int teamId);
        ChartVM GetTeamPartyContributionCurrentMonth(int teamId);
        (decimal target, decimal achieved) GetCurrentMonthTotals(int teamId);
    }
}
