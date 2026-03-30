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
            var list = _repo.GetAll(); // this includes PartyName via JOIN
            ViewBag.PartyList = _partyRepo.GetAll(); // fetch from tblSalesParty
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
