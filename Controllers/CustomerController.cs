using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerRepository _repo;

        public CustomerController(ICustomerRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Register()
        {
            ViewBag.StateList = _repo.GetStates();

            return View();
        }

        [HttpPost]
        public IActionResult Register(Models.Customer model)
        {
            if (_repo.IsMobileExists(model.MobileNumber))
            {
                TempData["Error"] = "Mobile number already exists!";
                return RedirectToAction("Register");
            }
            if (model.MobileNumber == null || model.MobileNumber.Length != 10)
            {
                ModelState.AddModelError("MobileNumber", "Mobile number must be 10 digits");
                return View(model);
            }

            model.RegisterDate = DateTime.Now;
            model.IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            bool result = _repo.Register(model);
            ViewBag.StateList = _repo.GetStates();

            TempData[result ? "Success" : "Error"] =
    result ? "Registration Successful! Redirecting to login..." : "Registration Failed!";

            return View(model); // stay on same page

        }

        [HttpGet]
        [Route("Customer")]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [Route("Customer")]

        public IActionResult Login(string MobileNumber, string UserPassword)
        {
            var user = _repo.Login(MobileNumber.Trim(), UserPassword.Trim());

            if (user != null)
            {
                HttpContext.Session.Clear();
                HttpContext.Session.SetInt32("CustomerID", user.CustomerID);
                HttpContext.Session.SetString("UserName", user.CustomerName);
                HttpContext.Session.SetString("MobileNumber", user.MobileNumber);
                HttpContext.Session.SetString("CompanyName", user.CompanyName);

                // 👉 Get modules from tblTopup
                var modules = _repo.GetCustomerModules(user.CustomerID);

                if (modules != null && modules.Any())
                {
                    return RedirectToAction("Dashboard");
                }
                else
                {
                    return RedirectToAction("Pricing"); // no active plan
                }
            }

            TempData["Error"] = "Invalid Mobile or Password!";
            return RedirectToAction("Login");
        }


        public IActionResult Dashboard()
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;
            if (customerId == 0)
            {
                return RedirectToAction("Login", "Customer");
            }

            SalesChartVM vm = new SalesChartVM
            {
                // 🔷 SALES MODULE
                TargetVsAchieved = _repo.GetTargetVsAchieved(customerId),
                TeamContribution = _repo.GetTeamContribution(customerId),
                PartyContribution = _repo.GetPartyContribution(customerId),

                TotalTarget = _repo.GetTotalTarget(customerId),
                TotalAchieved = _repo.GetTotalAchieved(customerId),
                TotalSales = _repo.GetTotalSales(customerId),

                // 🔷 PAYMENT MODULE
                TargetVsAchievedPayment = _repo.GetPaymentTargetVsAchieved(customerId),
                TeamContributionPayment = _repo.GetPaymentTeamContribution(customerId),
                PartyContributionPayment = _repo.GetPaymentPartyContribution(customerId),

                TotalTargetPayment = _repo.GetTotalPaymentTarget(customerId),
                TotalAchievedPayment = _repo.GetTotalPaymentAchieved(customerId),
                TotalSalesPayment = _repo.GetTotalPaymentSales(customerId),

                // 🔷 ACCOUNTING
                IncomeVsExpense = _repo.GetIncomeVsExpense(customerId),
                IncomeCategory = _repo.GetIncomeCategoryWise(customerId),
                ExpenseCategory = _repo.GetExpenseCategoryWise(customerId),

                TotalIncome = _repo.GetTotalIncome(customerId),
                TotalExpense = _repo.GetTotalExpense(customerId),

                CurrentMonthTotalIncome = _repo.GetCurrentMonthIncome(customerId),
                CurrentMonthTotalExpense = _repo.GetCurrentMonthExpense(customerId)

            };

            // =========================
            // 🔥 NEW DASHBOARD SUMMARY
            // =========================

            vm.CurrentTotalSales = _repo.GetTotalSalesAmount(customerId);
            vm.TotalCollection = _repo.GetTotalPaymentCollection(customerId);

            vm.TodaySales = _repo.GetTodaySales(customerId);
            vm.ThisMonthTarget = _repo.GetThisMonthTarget(customerId);
            vm.ThisMonthSales = _repo.GetThisMonthAchieved(customerId);

            vm.TodayPayment = _repo.GetTodayPayment(customerId);
            vm.ThisMonthPaymentTarget = _repo.GetThisMonthPaymentTarget(customerId);
            vm.ThisMonthPayment = _repo.GetThisMonthTargetAchieved(customerId);

            // 🔥 Profit (simple logic, you can change)
            vm.CurrentMonthProfit = vm.CurrentMonthTotalIncome - vm.CurrentMonthTotalExpense;

            // 🔥 Target %
            if (vm.ThisMonthTarget > 0)
                vm.TargetAchievedPercent = (vm.ThisMonthSales * 100) / vm.ThisMonthTarget;

            // Payment target

            // 🔥 Target %
            if (vm.ThisMonthPaymentTarget > 0)
                vm.TargetPaymentAchievedPercent = (vm.ThisMonthPayment * 100) / vm.ThisMonthPaymentTarget;


            // Rituals Chart 

            var rituals = _repo.GetTeamDailyRitualChart(customerId);

            // Last 7 days labels
            var dates = Enumerable.Range(0, 7)
                .Select(i => DateTime.Today.AddDays(-6 + i).ToString("dd MMM"))
                .ToList();

            // Group by team
            var teams = rituals.GroupBy(x => x.TeamName);

            var datasets = new List<object>();

            foreach (var team in teams)
            {
                var data = new List<int>();

                for (int i = 0; i < 7; i++)
                {
                    var date = DateTime.Today.AddDays(-6 + i).Date;

                    var record = team.FirstOrDefault(x => x.LogDate.Date == date);

                    data.Add(record != null ? record.Effectivness : 0);
                }

                datasets.Add(new
                {
                    label = team.Key,
                    data = data,
                    fill = false,
                    tension = 0.4
                });
            }

            ViewBag.RitualLabels = dates;
            ViewBag.RitualDatasets = datasets;


            return View(vm);
        }

        public IActionResult Pricing()
        {
            var modules = _repo.GetModulesWithFeatures();
            return View(modules);
        }

        [HttpPost]
        public IActionResult CreateOrder(int moduleId, string plan)
        {
            var module = _repo.GetModules().FirstOrDefault(x => x.ModuleID == moduleId);

            decimal amount = (plan == "yearly") ? module.Yearly : module.Price;

            int amountInPaise = (int)(amount * 100);

            RazorpayClient client = new RazorpayClient("rzp_test_CUDDI9GBKazdCU", "yjKGsGpMM2aaXbbhFTktbt2B");

            Dictionary<string, object> options = new Dictionary<string, object>();
            options.Add("amount", amountInPaise);
            options.Add("currency", "INR");
            options.Add("receipt", "ord_" + Guid.NewGuid().ToString("N").Substring(0, 20));

            Order order = client.Order.Create(options);

            return Json(new
            {
                orderId = order["id"].ToString(),
                amount = amountInPaise,
                key = "rzp_test_CUDDI9GBKazdCU",
                moduleId = moduleId,
                plan = plan
            });

        }

        [HttpPost]
        public IActionResult VerifyPayment([FromBody] PaymentsVM model)
        {
            try
            {
                string key = "rzp_test_CUDDI9GBKazdCU";
                string secret = "yjKGsGpMM2aaXbbhFTktbt2B";

                Dictionary<string, string> attributes = new Dictionary<string, string>();
                attributes.Add("razorpay_payment_id", model.razorpay_payment_id);
                attributes.Add("razorpay_order_id", model.razorpay_order_id);
                attributes.Add("razorpay_signature", model.razorpay_signature);

                Utils.verifyPaymentSignature(attributes); // ✅ correct method

                int customerId = Convert.ToInt32(HttpContext.Session.GetInt32("CustomerID"));
                string ip = HttpContext.Connection.RemoteIpAddress?.ToString();

                if (model.moduleId == 7)
                {
                    _repo.ActivateModule(customerId, 1, model.plan, model.razorpay_order_id, model.razorpay_payment_id, ip);
                    _repo.ActivateModule(customerId, 2, model.plan, model.razorpay_order_id, model.razorpay_payment_id, ip);
                    _repo.ActivateModule(customerId, 3, model.plan, model.razorpay_order_id, model.razorpay_payment_id, ip);
                    _repo.ActivateModule(customerId, 7, model.plan, model.razorpay_order_id, model.razorpay_payment_id, ip);

                }
                else
                {
                    _repo.ActivateModule(customerId, model.moduleId, model.plan, model.razorpay_order_id, model.razorpay_payment_id, ip);
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public IActionResult Logout()
        {
            try
            {

                Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate, max-age=0";
                Response.Headers["Pragma"] = "no-cache";
                Response.Headers["Expires"] = "-1";
                Response.Headers["X-Frame-Options"] = "DENY";
                Response.Headers["X-Content-Type-Options"] = "nosniff";

                var userName = HttpContext.Session.GetString("UserName");
                var customerId = HttpContext.Session.GetString("CustomerID");

                HttpContext.Session.Clear();

                foreach (var cookie in Request.Cookies.Keys)
                {
                    Response.Cookies.Append(cookie, "", new Microsoft.AspNetCore.Http.CookieOptions
                    {
                        Expires = DateTime.UtcNow.AddDays(-1),
                        Path = "/"
                    });
                }

                System.Diagnostics.Debug.WriteLine($"User {userName} (ID: {customerId}) logged out at {DateTime.Now}");

                return RedirectToAction("Login", "Customer");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logout error: {ex.Message}");
                return RedirectToAction("Login", "Customer");
            }
        }


    }
}
