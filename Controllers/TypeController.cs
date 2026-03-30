using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{


    public class TypeController : Controller
    {
        private readonly ITypeRepository _repo;

        public TypeController(ITypeRepository repo)
        {
            _repo = repo;
        }

        public IActionResult AccountType()
        {
            var list = _repo.GetAll();
            return View(list);
        }


        [HttpPost]
        public IActionResult Save(TypeModel model)
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerID");

            if (model.TypeID == 0)
            {
                _repo.Insert(model, customerId.Value);
                TempData["Success"] = "Type added successfully!";

            }
            else
            {
                _repo.Update(model);
                TempData["Success"] = "Type Updated successfully!";

            }

            return RedirectToAction("AccountType");
        }

        public IActionResult Edit(int id)
        {
            var data = _repo.GetById(id);
            return Json(data);
        }

        public IActionResult Delete(int id)
        {
            var result = _repo.Delete(id);

            if (result == "Deleted")
                TempData["Success"] = "Deleted successfully!";
            else
                TempData["Error"] = result;

            return RedirectToAction("AccountType");
        }

    }

}
