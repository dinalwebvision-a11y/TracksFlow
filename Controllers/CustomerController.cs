using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerRepository _repo;

        public CustomerController(ICustomerRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Register()
        {
            ViewBag.StateList = _repo.GetStates();

            return View();
        }

        [HttpPost]
        public IActionResult Register(Customer model)
        {
            if (_repo.IsMobileExists(model.MobileNumber))
            {
                TempData["Error"] = "Mobile number already exists!";
                return RedirectToAction("Index");
            }
            if (model.MobileNumber == null || model.MobileNumber.Length != 10)
            {
                ModelState.AddModelError("MobileNumber", "Mobile number must be 10 digits");
                return View(model);
            }

            model.RegisterDate = DateTime.Now;
            model.IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            bool result = _repo.Register(model);

            //TempData[result ? "Success" : "Error"] =
            //    result ? "Registration Successful!" : "Registration Failed!";

            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string MobileNumber, string UserPassword)
        {

            var user = _repo.Login(MobileNumber.Trim(), UserPassword.Trim());

            if (user != null)
            {
                HttpContext.Session.SetInt32("CustomerID", user.CustomerID);
                HttpContext.Session.SetString("UserName", user.CustomerName);
               // TempData["Success"] = "Login Successful!";
                return RedirectToAction("Dashboard");
            }

            TempData["Error"] = "Invalid Mobile or Password!";
            return RedirectToAction("Login");
        }

        public IActionResult Dashboard()
        {
            return View();
        }

    }
}
