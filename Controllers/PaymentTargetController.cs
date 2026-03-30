using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class PaymentTargetController : Controller
    {
        private readonly IPaymentTargetRepository _repo;

        public PaymentTargetController(IPaymentTargetRepository repo)
        {
            _repo = repo;
        }

        public IActionResult PaymentTarget()
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            ViewBag.TeamList = _repo.GetTeams(customerId);
            ViewBag.MonthList = _repo.GetMonths();
            ViewBag.YearList = _repo.GetYears();

            var data = _repo.GetAll(customerId);

            return View(data);
        }

        [HttpPost]
        public IActionResult Save(PaymentTarget model)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;
            string ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            _repo.Insert(model, customerId, ip);

            TempData["Success"] = "Target Added Successfully";
            return RedirectToAction("PaymentTarget");
        }

    }
}
