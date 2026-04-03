using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class DailyRitualsController : Controller
    {
        private readonly IDailyRitualsRepository _repo;

        public DailyRitualsController(IDailyRitualsRepository repo)
        {
            _repo = repo;
        }

        public IActionResult DailyRituals(int id = 0)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            DailyRitualsVM vm = new DailyRitualsVM();
            vm.RitualList = _repo.GetByCustomer(customerId); // ✅ FILTERED
            _repo.InsertDailyTasks();

            return View(vm);
        }

        [HttpPost]
        public IActionResult Save(DailyRitualsVM model)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;
            model.Ritual.CustomerID = customerId;

            if (model.Ritual.LogID > 0)
            {
                _repo.Update(model.Ritual); // ✅ EDIT
                TempData["Success"] = "Updated successfully!";
            }
            else
            {
                _repo.Insert(model.Ritual); // ✅ ADD
                TempData["Success"] = "Added successfully!";
            }

            return RedirectToAction("DailyRituals");
        }

        public IActionResult Edit(int id)
        {
            return RedirectToAction("DailyRituals", new { id });
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            TempData["Success"] = "Module deleted successfully!";
            return RedirectToAction("DailyRituals");
        }

        [HttpPost]
        public IActionResult UpdateStatus([FromBody] DailyTaskUpdateVM model)
        {
            _repo.UpdateTaskStatus(model.LogID, model.IsCompleted);
            return Json(new { success = true });
        }

    }

}
