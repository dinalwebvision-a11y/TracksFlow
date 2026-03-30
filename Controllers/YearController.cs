using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class YearController : Controller
    {
        private readonly IYearRepository _repo;

        public YearController(IYearRepository year)
        {
            _repo = year;
        }

        public IActionResult Year()
        {
            var list = _repo.GetAll();
            return View(list);
        }

        [HttpPost]
        public IActionResult Save(Year y)
        {
            _repo.Save(y);

            if (y.YearID == 0)
                TempData["Success"] = "Year added successfully!";
            else
                TempData["Success"] = "Year updated successfully!";

            return RedirectToAction("Year");
        }

        public IActionResult Edit(int id)
        {
            var data = _repo.GetById(id);
            return Json(data);
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            TempData["Success"] = "Year deleted successfully!";
            return RedirectToAction("Year");
        }
    }

}
