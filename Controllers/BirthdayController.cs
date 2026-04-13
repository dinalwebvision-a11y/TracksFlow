using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class BirthdayController : Controller
    {
        private readonly IBirthdayRepository _repo;

        public BirthdayController(IBirthdayRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Birthday()
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            if (customerId == 0)
                return RedirectToAction("Login", "Customer");

            BirthdayVM vm = new BirthdayVM
            {
                PartyBirthdays = _repo.GetTodayPartyBirthdays(customerId),
                TeamBirthdays = _repo.GetTodayTeamBirthdays(customerId)
            };

            return View(vm);
        }
    }

}
