using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class PaymentModulereportController : Controller
    {
            private readonly IPaymentModulereportRepository _repo;


            public PaymentModulereportController(IPaymentModulereportRepository repo)
            {
                _repo = repo;
            }
            public IActionResult TargetStatusPayment(int? monthId, int? yearId)
            {
                int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

                var data = _repo.GetTargetMonthWisePayment(customerId, monthId, yearId);

                ViewBag.MonthId = monthId;
                ViewBag.YearId = yearId;

                return View(data);

            }

            public IActionResult TeamPaymentReport(DateTime? fromDate, DateTime? toDate)
            {
                int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

                var data = _repo.GetTeamWisePayment(customerId, fromDate, toDate);

                ViewBag.FromDate = fromDate;
                ViewBag.ToDate = toDate;

                return View(data);
            }

            public IActionResult PartyPaymentReport(DateTime? fromDate, DateTime? toDate)
            {
                int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

                var data = _repo.GetPartyWisePayment(customerId, fromDate, toDate);

                ViewBag.FromDate = fromDate;
                ViewBag.ToDate = toDate;

                return View(data);
            }

            public IActionResult MonthPaymentReport(int? month, int? year)
            {
                int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

                var data = _repo.GetMonthWisePayment(customerId, month, year);

                ViewBag.Month = month;
                ViewBag.Year = year;

                return View(data);

            }

            public IActionResult PaymentTeamEffectiveness(int? monthId, int? yearId)
            {
                int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;
                var data = _repo.GetPaymentReport(customerId, monthId, yearId);

                ViewBag.MonthId = monthId;
                ViewBag.YearId = yearId;

                return View(data);
            }

        }

    }
