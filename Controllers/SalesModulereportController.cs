using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class SalesModulereportController : Controller
    {
        private readonly ISalesModulereportRepository _repo;


        public SalesModulereportController(ISalesModulereportRepository repo)
        {
            _repo = repo;
        }
        public IActionResult TargetStatus(int? monthId, int? yearId)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            var data = _repo.GetTargetMonthWise(customerId, monthId, yearId);

            ViewBag.MonthId = monthId;
            ViewBag.YearId = yearId;

            return View(data);

        }

        public IActionResult TeamSalesReport(DateTime? fromDate, DateTime? toDate)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            var data = _repo.GetTeamWiseSales(customerId, fromDate, toDate);

            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;

            return View(data);
        }

        public IActionResult PartySalesReport(DateTime? fromDate, DateTime? toDate)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            var data = _repo.GetPartyWiseSales(customerId, fromDate, toDate);

            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;

            return View(data);
        }

        public IActionResult MonthSalesReport(int? month, int? year)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            var data = _repo.GetMonthWiseSales(customerId, month, year);

            ViewBag.Month = month;
            ViewBag.Year = year;

            return View(data);

        }

        public IActionResult SalesTeamEffectiveness(int? monthId, int? yearId)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;
            var data = _repo.GetSalesTeameffectivness(customerId, monthId, yearId);

            ViewBag.MonthId = monthId;
            ViewBag.YearId = yearId;

            return View(data);
        }

    }

}
