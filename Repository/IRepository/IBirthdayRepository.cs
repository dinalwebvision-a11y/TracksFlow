using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IBirthdayRepository
    {
        List<PartyBirthday> GetTodayPartyBirthdays(int customerId);
        List<TeamBirthday> GetTodayTeamBirthdays(int customerId);

    }
}
