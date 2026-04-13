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
        [Route("Partner")]

        public IActionResult PartnerLogin()
        {
            return View();
        }

        // 🔹 POST: Login
        [HttpPost]
        [Route("Partner")]

        public IActionResult PartnerLogin(string MobileNumber, string Password)
        {
            var user = _repo.Login(MobileNumber, Password);

            if (user != null)
            {
                HttpContext.Session.SetInt32("PartnerID", user.PartnerID);
                HttpContext.Session.SetString("PartnerName", user.PartnerName);
                HttpContext.Session.SetString("MobileNumber", user.MobileNumber);

                return RedirectToAction("PartnerAddCustomer", "PartnerAddCustomer");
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
            try
            {

                Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate, max-age=0";
                Response.Headers["Pragma"] = "no-cache";
                Response.Headers["Expires"] = "-1";
                Response.Headers["X-Frame-Options"] = "DENY";
                Response.Headers["X-Content-Type-Options"] = "nosniff";

                var userName = HttpContext.Session.GetString("UserName");
                var customerId = HttpContext.Session.GetString("CustomerID");

                HttpContext.Session.Clear();

                foreach (var cookie in Request.Cookies.Keys)
                {
                    Response.Cookies.Append(cookie, "", new Microsoft.AspNetCore.Http.CookieOptions
                    {
                        Expires = DateTime.UtcNow.AddDays(-1),
                        Path = "/"
                    });
                }

                System.Diagnostics.Debug.WriteLine($"User {userName} (ID: {customerId}) logged out at {DateTime.Now}");

                return RedirectToAction("PartnerLogin", "PartnerPanel");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logout error: {ex.Message}");
                return RedirectToAction("PartnerLogin", "PartnerPanel");
            }
        }


    }
}
