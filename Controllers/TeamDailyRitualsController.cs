using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class TeamDailyRitualsController : Controller
    {
        private readonly ITeamDailyRitualsRepository _repo;

        public TeamDailyRitualsController(ITeamDailyRitualsRepository repo)
        {
            _repo = repo;
        }

        public IActionResult TeamDailyRituals(int id = 0)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            TeamDailyRitualsVM vm = new TeamDailyRitualsVM();

            
            // 🔥 MASTER LIST (optional if you still need it)
            vm.RitualList = _repo.GetByCustomer(customerId);

           
            // 🔥 TEAM DROPDOWN
            vm.TeamList = _repo.GetTeams(customerId);

            // 🔥 EDIT MODE
            if (id > 0)
                vm.Ritual = _repo.GetById(id);
            else
                vm.Ritual = new TeamDailyRituals();

            return View(vm);
        }


        [HttpPost]
        public IActionResult Save(TeamDailyRitualsVM model)
        {
            var testId = model.Ritual.LogID; // 🔥 check this in debugger

            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;
            model.Ritual.CustomerID = customerId;

            if (model.Ritual.LogID > 0)
            { 
                _repo.Update(model.Ritual);
            TempData["Success"] = "Daily task Updated successfully!";
            }
            else { 
                _repo.Insert(model.Ritual);
            TempData["Success"] = "Daily task added successfully!";
            }

            return RedirectToAction("TeamDailyRituals");
        }

        public IActionResult Edit(int id)
        {
            return RedirectToAction("TeamDailyRituals", new { id });
        }

        [HttpPost]
        public IActionResult Delete([FromBody] int id)
        {
            _repo.Delete(id);
            TempData["Success"] = "Daily task Deleted successfully!";

            return Json(new { success = true });
        }

        public IActionResult TeamProductivity(int id)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            TeamDailyRitualsVM vm = new TeamDailyRitualsVM();

          
            // 🔥 MASTER LIST (optional if you still need it)
            vm.RitualList = _repo.GetByCustomer(customerId);

            // 🔥 DAILY TASK LIST (THIS WAS MISSING)
            vm.TaskList = _repo.GetDailyTeamTasks(customerId);

            // 🔥 TEAM DROPDOWN
            vm.TeamList = _repo.GetTeams(customerId);

            
            return View(vm);
        }

    }

}
