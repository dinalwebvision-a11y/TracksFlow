using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class ModuleController : Controller
    {
        private readonly IModuleRepository _repo;

        public ModuleController(IModuleRepository config)
        {
            _repo = config;
        }

        public IActionResult Module()
        {
            var list = _repo.GetAll();
            return View(list);
        }

        [HttpPost]
        public IActionResult Save(Module m)
        {
            _repo.Save(m);
            TempData["Success"] = m.ModuleID == 0
    ? "Module added successfully!"
    : "Module updated successfully!";

            return RedirectToAction("Module");
        }

        public IActionResult Edit(int id)
        {
            var data = _repo.GetById(id);
            return Json(data);
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            TempData["Success"] = "Module deleted successfully!";
            return RedirectToAction("Module");
        }


    }

}
