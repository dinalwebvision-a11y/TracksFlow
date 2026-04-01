using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class DailyPaymentController : Controller
    {
        private readonly IDailyPaymentRepository _repo;
        private readonly ISalesPartyRepository _partyRepo;


        public DailyPaymentController(IDailyPaymentRepository repo, ISalesPartyRepository partyRepo)
        {
            _repo = repo;
            _partyRepo = partyRepo;
        }
        public IActionResult AddDailyPayment()
        {
            int teamId = HttpContext.Session.GetInt32("TeamID") ?? 0;


            var list = _repo.GetAll(); // this includes PartyName via JOIN
            ViewBag.PartyList = _partyRepo.GetAll(); // fetch from tblSalesParty

            var dashboard = _repo.GetCurrentMonthTarget(teamId);

            ViewBag.Target = dashboard.TargetAmount;
            ViewBag.Achieved = dashboard.Achieved;
            ViewBag.Percentage = dashboard.AchievedPer;

            return View(list);
        }
        [HttpPost]
        public IActionResult AddDailyPayment(PaymentLog model)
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

            return RedirectToAction("AddDailyPayment");
        }

    }
}
