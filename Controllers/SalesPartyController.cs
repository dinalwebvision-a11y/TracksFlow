using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class SalesPartyController : Controller
    {
        private readonly ISalesPartyRepository _repo;

        public SalesPartyController(ISalesPartyRepository repo)
        {
            _repo = repo;
        }

        public IActionResult SalesParty()
        {
            var list = _repo.GetAll();
            return View(list);
        }

        [HttpPost]
        public IActionResult Save(SalesParty model)
        {
            if (model.PartyID == 0)
            { 
                _repo.Insert(model);
            TempData["Success"] = "Sales Party added successfully!";
            }
            else
            { 
                _repo.Update(model);
                TempData["Success"] = "Sales Party Updated successfully!";

            }
            return RedirectToAction("SalesParty");
        }

        public IActionResult Edit(int id)
        {
            var data = _repo.GetById(id);
            return Json(data);
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            TempData["Success"] = "Sales Party Deleted successfully!";

            return RedirectToAction("SalesParty");
        }
    }

}
