using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class SalesTeamController : Controller
    {
        private readonly ISalesTeamRepository _repo;

        public SalesTeamController(ISalesTeamRepository repo)
        {
            _repo = repo;
        }

        public IActionResult SalesTeam()
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerID");

            return View(_repo.GetAll(customerId));
        }

        [HttpPost]
        public IActionResult Save(SalesTeam model)
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerID");

            if (model.TeamID == 0)
            {
                string result = _repo.Insert(model, customerId);

                if (result == "Mobile number already in use")
                {
                    TempData["Error"] = result;
                    return RedirectToAction("SalesTeam");
                }
            }
            else
            {
                _repo.Update(model);
            }

            TempData["Success"] = "Saved Successfully";
            return RedirectToAction("SalesTeam");
        }


        public IActionResult Edit(int id)
        {
            return Json(_repo.GetById(id));
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            TempData["Success"] = "Deleted Successfully";
            return RedirectToAction("SalesTeam");
        }
    }

}
