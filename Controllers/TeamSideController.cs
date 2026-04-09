using Microsoft.AspNetCore.Http;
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
            _repo.InsertDailyTasksTeam(); // 🔥 important

            var list = _repo.GetTeamTasks(teamId);

            return View(list);
        }

        [HttpPost]
        public IActionResult AddTask(TeamDailyRitual model)
        {
            int? teamId = HttpContext.Session.GetInt32("TeamID");

            if (teamId == null)
            {
                return RedirectToAction("Login", "Teampanel");
            }

            model.TeamID = teamId.Value;

            // 🔥 Fetch CustomerID automatically
            int customerId = _repo.GetCustomerIdByTeam(model.TeamID);

            if (customerId == 0)
            {
                // no customer found → prevent insert
                ModelState.AddModelError("", "Customer not found for this team.");
                return RedirectToAction("TeamTasks");
            }

            model.CustomerID = customerId;

            _repo.Add(model);

            return RedirectToAction("TeamTasks");
        }


        public IActionResult DeleteTask(int id)
        {
            _repo.Delete(id);
            return RedirectToAction("TeamTasks");
        }


        [HttpPost]
        public IActionResult UpdateStatus([FromBody] TeamTaskVM model)
        {
            _repo.UpdateTeamTaskStatus(model.LogID, model.IsCompleted);
            return Json(new { success = true });
        }

    }
}
