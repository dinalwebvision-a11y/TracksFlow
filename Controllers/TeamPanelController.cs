using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class TeamPanelController : Controller
    {
        private readonly ITeamPanelRepository _repo;

        public TeamPanelController(ITeamPanelRepository config)
        {
            _repo = config;
        }

        [HttpGet]
        [Route("Team")]

        public IActionResult TeamLogin()
        {
            return View();
        }
        [HttpPost]
        [Route("Team")]

        public IActionResult TeamLogin(string MobileNumber, string Password)
        {
            var user = _repo.Login(MobileNumber, Password);

            if (user != null)
            {
                HttpContext.Session.SetInt32("TeamID", user.TeamID);
                HttpContext.Session.SetString("UserName", user.UserName);

                return RedirectToAction("Dashboard", "TeamPanel");
            }

            TempData["Error"] = "Invalid Mobile Number or Password";
            return View();
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        [HttpGet]
        public IActionResult TeamPaymentLogin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult TeamPaymentLogin(string MobileNumber, string Password)
        {
            var user = _repo.PaymentTeamLogin(MobileNumber, Password);

            if (user != null)
            {
                HttpContext.Session.SetInt32("TeamID", user.TeamID);
                HttpContext.Session.SetString("UserName", user.UserName);

                return RedirectToAction("TeamPaymentDashboard", "TeamPanel");
            }

            TempData["Error"] = "Invalid Mobile Number or Password";
            return View();
        }

        public IActionResult TeamPaymentDashboard()
        {
            return View();
        }
    }
}
