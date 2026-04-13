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

            //_repo.InsertDailyTasks(customerId); // 🔥 FIXED

            DailyRitualsVM vm = new DailyRitualsVM();
            vm.RitualList = _repo.GetAll(customerId);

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
            TempData["Success"] = " deleted successfully!";
            return RedirectToAction("DailyRituals");
        }

        [HttpPost]
        public IActionResult UpdateStatus([FromBody] DailyTaskUpdateVM model)
        {
            _repo.UpdateTaskStatus(model.LogID, model.IsCompleted);
            return Json(new { success = true });
        }

        public IActionResult MyProductivity()
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            if (customerId == 0)
            {
                return RedirectToAction("Login", "Customer");
            }

            var data = _repo.GetCustomerProductivity(customerId);

            return View(data);

        }

        public IActionResult TodayTask(DateTime? selectedDate)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            DateTime date = selectedDate ?? DateTime.Today;

            // 🔥 Insert ONLY for today
            if (date.Date == DateTime.Today)
            {
                _repo.InsertDailyTasks(customerId, date);
            }

            DailyRitualsVM vm = new DailyRitualsVM
            {
                SelectedDate = date,
                RitualList = _repo.GetTasksByDate(customerId, date)
            };

            return View(vm);
        }

    }

}
