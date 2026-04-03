using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class TeamSideController : Controller
    {
        private readonly ITeamSideRepository _repo;

        public TeamSideController(ITeamSideRepository repo)
        {
            _repo = repo;
        }

        public IActionResult TeamTasks()
        {
            int teamId = HttpContext.Session.GetInt32("TeamID") ?? 0;

            var list = _repo.GetTeamTasks(teamId);

            return View(list);
        }

        [HttpPost]
        public IActionResult UpdateStatus([FromBody] TeamTaskVM model)
        {
            _repo.UpdateTeamTaskStatus(model.LogID, model.IsCompleted);
            return Json(new { success = true });
        }

    }
}
