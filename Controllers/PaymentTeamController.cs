using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class PaymentTeamController : Controller
    {
        private readonly IPaymentTeamRepository _repo;

        public PaymentTeamController(IPaymentTeamRepository repo)
        {
            _repo = repo;
        }

        public IActionResult PaymentTeam()
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerID");

            return View(_repo.GetAll(customerId));
        }

        [HttpPost]
        public IActionResult Save(PaymentTeam model)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            if (model.TeamID > 0)
            {
                _repo.Update(model, customerId);   // ✅ UPDATE
                TempData["Success"] = "Updated Successfully";
            }
            else
            {
                string result = _repo.Insert(model, customerId);

                if (result == "Mobile number already in use")
                {
                    TempData["Error"] = result;
                    return RedirectToAction("PaymentTeam");
                }
                TempData["Success"] = "Added Successfully";
            }

            return RedirectToAction("PaymentTeam");
        }


        public IActionResult Edit(int id)
        {
            return Json(_repo.GetById(id));
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            TempData["Success"] = "Deleted Successfully";
            return RedirectToAction("PaymentTeam");
        }
    }
}
