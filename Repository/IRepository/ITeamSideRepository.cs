using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ITeamSideRepository
    {
        List<TeamTaskVM> GetTeamTasks(int teamId);
        void UpdateTeamTaskStatus(int logId, bool isCompleted);
    }
}
