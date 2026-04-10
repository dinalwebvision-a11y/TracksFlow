using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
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
                HttpContext.Session.SetString("Name", user.UserName);
                HttpContext.Session.SetString("TeamType", user.TeamType);
                // "SalesTeam" OR "PaymentTeam"

                return RedirectToAction("Dashboard", "TeamPanel");
            }

            TempData["Error"] = "Invalid Mobile Number or Password";
            return View();
        }

        public IActionResult Dashboard()
        {
            int teamId = HttpContext.Session.GetInt32("TeamID") ?? 0;
            string teamType = HttpContext.Session.GetString("TeamType");


            if (teamId == 0)
                return RedirectToAction("TeamLogin", "TeamPanel");

            TeamDashboardVM vm = new TeamDashboardVM
            {
                TargetVsAchieved = _repo.GetTeamMonthlyTargetVsAchieved(teamId, teamType),
                PartyContribution = _repo.GetTeamPartyContributionCurrentMonth(teamId , teamType)
            };

            // ✅ CURRENT MONTH ONLY
            var totals = _repo.GetCurrentMonthTotals(teamId, teamType);

            vm.TotalTarget = totals.target;
            vm.TotalAchieved = totals.achieved;

            return View(vm);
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
                HttpContext.Session.Clear();
                HttpContext.Session.SetInt32("TeamID", user.TeamID);
                HttpContext.Session.SetString("Name", user.UserName);

                return RedirectToAction("TeamPaymentDashboard", "TeamPanel");
            }

            TempData["Error"] = "Invalid Mobile Number or Password";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            // Prevent browser caching
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            return RedirectToAction("TeamLogin", "TeamPanel");
        }



        public IActionResult TeamPaymentDashboard()
        {
            return View();
        }
    }
}
