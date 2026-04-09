using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Repository;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class PartnerPanelController : Controller
    {
        private readonly IPartnerPanelRepository _repo;

        public PartnerPanelController(IPartnerPanelRepository repo)
        {
            _repo = repo;
        }

        // 🔹 GET: Login Page
        public IActionResult PartnerLogin()
        {
            return View();
        }

        // 🔹 POST: Login
        [HttpPost]
        public IActionResult PartnerLogin(string MobileNumber, string Password)
        {
            var user = _repo.Login(MobileNumber, Password);

            if (user != null)
            {
                HttpContext.Session.SetInt32("PartnerID", user.PartnerID);
                HttpContext.Session.SetString("PartnerName", user.PartnerName);
                HttpContext.Session.SetString("MobileNumber", user.MobileNumber);

                return RedirectToAction("PartnerDashboard");
            }

            TempData["Error"] = "Invalid Mobile Number or Password";
            return View();
        }

        // 🔹 Dashboard
        public IActionResult PartnerDashboard()
        {
            if (HttpContext.Session.GetInt32("PartnerID") == null)
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        // 🔹 Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("PartnerLogin");
        }

    }
}
