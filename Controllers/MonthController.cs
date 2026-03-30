using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class MonthController : Controller
    {
        private readonly IMonthRepository _repo;

        public MonthController(IMonthRepository month)
        {
            _repo = month;
        }

        public IActionResult Month()
        {
            var list = _repo.GetAll();
            return View(list);
        }

        [HttpPost]
        public IActionResult Save(Month m)
        {
            _repo.Save(m);

            if (m.MonthID == 0)
                TempData["Success"] = "Month added successfully!";
            else
                TempData["Success"] = "Month updated successfully!";

            return RedirectToAction("Month");
        }

        public IActionResult Edit(int id)
        {
            var data = _repo.GetById(id);
            return Json(data);
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            TempData["Success"] = "Month deleted successfully!";
            return RedirectToAction("Month");
        }
    }

}
