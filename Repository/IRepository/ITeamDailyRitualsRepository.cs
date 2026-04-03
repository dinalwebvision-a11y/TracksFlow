using Microsoft.AspNetCore.Mvc.Rendering;
using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ITeamDailyRitualsRepository
    {
        List<TeamDailyRituals> GetByCustomer(int customerId);
        TeamDailyRituals GetById(int id);
        void Insert(TeamDailyRituals model);
        void Update(TeamDailyRituals model);
        void Delete(int id);
        void InsertDailyTasksTeam();
        List<TeamDailyTaskVM> GetDailyTeamTasks();

        List<SelectListItem> GetTeams(); // 🔥 dropdown
    }

}
