using Microsoft.AspNetCore.Mvc.Rendering;
using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ITeamSideRepository
    {
        List<TeamTaskVM> GetTeamTasks(int teamId);
        void InsertDailyTasksTeam();
        void UpdateTeamTaskStatus(int logId, bool isCompleted);

       // List<TeamDailyRitual> GetByTeam(int teamId);
        void Add(TeamDailyRitual model);
        void Delete(int logId);
        int GetCustomerIdByTeam(int teamId);
        // List<SelectListItem> GetCustomersByTeam(int teamId);

    }
}
