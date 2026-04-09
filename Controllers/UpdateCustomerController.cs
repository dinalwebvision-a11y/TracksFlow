using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class UpdateCustomerController : Controller
    {
        private readonly IUpdateCustomerRepository _repo;

        public UpdateCustomerController(IUpdateCustomerRepository update)
        {
            _repo = update;
        }
        public IActionResult UpdateProfile()
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            if (customerId == 0)
                return RedirectToAction("Login");

            var customer = _repo.GetById(customerId); // you must already have this
            ViewBag.StateList = _repo.GetStates();

            return View(customer);
        }

        // POST
        [HttpPost]
        public IActionResult UpdateProfile(Customer model)
        {
            if (ModelState.IsValid)
            {
                _repo.UpdateCustomer(model);
                TempData["Success"] = "Profile Updated Successfully!";
                ViewBag.StateList = _repo.GetStates();

                return RedirectToAction("UpdateProfile");

            }
            ViewBag.StateList = _repo.GetStates();

            return RedirectToAction("UpdateProfile");
        }

    }
}
