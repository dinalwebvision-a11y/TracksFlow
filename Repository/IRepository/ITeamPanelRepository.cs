using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ITeamPanelRepository
    {
        SalesTeam Login(string mobileNumber, string password);
        SalesTeam PaymentTeamLogin(string mobileNumber, string password);
        ChartVM GetTeamMonthlyTargetVsAchieved(int teamId , string teamType);
        ChartVM GetTeamPartyContributionCurrentMonth(int teamId, string teamType);
        (decimal target, decimal achieved) GetCurrentMonthTotals(int teamId, string teamType)
;    }
}
