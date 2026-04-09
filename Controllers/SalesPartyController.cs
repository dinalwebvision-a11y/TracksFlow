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
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            var list = _repo.GetByCustomer(customerId);

            return View(list);
        }


        [HttpPost]
        public IActionResult Save(SalesParty model)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            model.CustomerID = customerId; // 🔥 IMPORTANT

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

            try
            {
                _repo.Delete(id);
                TempData["Success"] = "Sales Party Deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            
            return RedirectToAction("SalesParty");
        }
    }

}
