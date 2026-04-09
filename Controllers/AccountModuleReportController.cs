using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class AccountModuleReportController : Controller
    {
        private readonly IAccountModuleReportRepository _repo;

        public AccountModuleReportController(IAccountModuleReportRepository repo)
        {
            _repo = repo;
        }
        public IActionResult DailyReport(DateTime? fromDate, DateTime? toDate)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            if (customerId == 0)
            {
                return RedirectToAction("Login", "Customer");
            }

            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;

            var data = _repo.GetDailyProfitLoss(customerId, fromDate, toDate);

            return View(data);
        }

        public IActionResult IncomeReport(DateTime? fromDate, DateTime? toDate, int? typeId)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            if (customerId == 0)
                return RedirectToAction("Login", "Customer");

            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;
            ViewBag.TypeID = typeId;

            // Dropdown data
            ViewBag.TypeList = _repo.GetIncomeTypes(customerId);

            var data = _repo.GetIncomeReport(customerId, fromDate, toDate, typeId);

            return View(data);
        }   
        public IActionResult ExpenseReport(DateTime? fromDate, DateTime? toDate, int? typeId)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            if (customerId == 0)
                return RedirectToAction("Login", "Customer");

            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;
            ViewBag.TypeID = typeId;

            // Dropdown data
            ViewBag.TypeList = _repo.GetExpenseTypes(customerId);

            var data = _repo.GetExpenseReport(customerId, fromDate, toDate, typeId);

            return View(data);
        }


    }
}
