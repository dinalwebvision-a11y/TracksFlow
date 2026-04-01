using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class PartnerAddCustomerController : Controller
    {
        private readonly IPartnerAddCustomerReository _repo;

        public PartnerAddCustomerController(IPartnerAddCustomerReository repo)
        {
            _repo = repo;
        }

        // 🔹 GET: Add Customer
        public IActionResult PartnerAddCustomer()
        {
            ViewBag.StateList = _repo.GetStates();
            return View();
        }

        // 🔹 POST: Add Customer
        [HttpPost]
        public IActionResult PartnerAddCustomer(Customer model)
        {
            
                _repo.Insert(model);
            ViewBag.StateList = _repo.GetStates();
            TempData["Success"] = "Customer Add Successfully ";

            return RedirectToAction("PartnerAddCustomer");
            

            //ViewBag.StateList = _repo.GetStates();
            //return View(model);
        }

    }
}
