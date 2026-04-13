using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class DailySalesController : Controller
    {
        private readonly IDailySalesRepository _repo;
        private readonly ISalesPartyRepository _partyRepo;


        public DailySalesController(IDailySalesRepository repo, ISalesPartyRepository partyRepo)
        {
            _repo = repo;
            _partyRepo = partyRepo;
        }
        public IActionResult AddDailySales()
        {
            int teamId = HttpContext.Session.GetInt32("TeamID") ?? 0;

            // ✅ GET CUSTOMER ID FROM TEAM
            int customerId = _partyRepo.GetCustomerIdByTeam(teamId);


            var list = _repo.GetAll(teamId); // ✅ PASS teamId

            ViewBag.PartyList = _partyRepo.GetByTeamCustomer(customerId);
            ViewBag.ProductList = _repo.GetByCustomer(customerId);


            var dashboard = _repo.GetCurrentMonthTarget(teamId);

            ViewBag.Target = dashboard.TargetAmount;
            ViewBag.Achieved = dashboard.Achieved;
            ViewBag.Percentage = dashboard.AchievedPer;

            return View(list);
        }
        [HttpPost]
        public IActionResult AddDailySales(SalesLog model)
        {
            // get TeamID from session
            model.TeamID = HttpContext.Session.GetInt32("TeamID") ?? 0;

            if (model.TeamID == 0)
            {
                TempData["Error"] = "Session expired. Please login again.";
                return RedirectToAction("TeamLogin");
            }

            _repo.Insert(model);
            TempData["Success"] = "Sales Add Successfully ";

            return RedirectToAction("AddDailySales");
        }

    }
}
