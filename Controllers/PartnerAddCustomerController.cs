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
            int partnerId = HttpContext.Session.GetInt32("PartnerID") ?? 0;

            if (partnerId == 0)
                return RedirectToAction("Login", "Account");

            CustomerPageVM vm = new CustomerPageVM
            {
                Customer = new Customer(),
                CustomerList = _repo.GetCustomersByPartner(partnerId)
            };

            return View(vm);

        }

        // 🔹 POST: Add Customer
        [HttpPost]
        public IActionResult PartnerAddCustomer(CustomerPageVM vm)
        {
            int partnerId = HttpContext.Session.GetInt32("PartnerID") ?? 0;


            if (partnerId == 0)
                return RedirectToAction("Login", "Account");

            _repo.Insert(vm.Customer, partnerId);
            ViewBag.StateList = _repo.GetStates();

            TempData["Success"] = "Customer Add Successfully ";

            // reload list after insert
            vm.CustomerList = _repo.GetCustomersByPartner(partnerId);

            // clear form
            vm.Customer = new Customer();


            return RedirectToAction("PartnerAddCustomer");


        }

    }
}
