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
                return RedirectToAction("Login");
            }
            if (model.MobileNumber == null || model.MobileNumber.Length != 10)
            {
                ModelState.AddModelError("MobileNumber", "Mobile number must be 10 digits");
                return View(model);
            }

            model.RegisterDate = DateTime.Now;
            model.IPAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

            bool result = _repo.Register(model);

            //TempData[result ? "Success" : "Error"] =
            //    result ? "Registration Successful!" : "Registration Failed!";

            return RedirectToAction("Login");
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
                HttpContext.Session.SetInt32("CustomerID", user.CustomerID);
                HttpContext.Session.SetString("UserName", user.CustomerName);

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
            SalesChartVM vm = new SalesChartVM
            {
                TargetVsAchieved = _repo.GetTargetVsAchieved(customerId),
                TeamContribution = _repo.GetTeamContribution(customerId),
                PartyContribution = _repo.GetPartyContribution(customerId),

                TotalTarget = _repo.GetTotalTarget(customerId),
                TotalAchieved = _repo.GetTotalAchieved(customerId),
                TotalSales = _repo.GetTotalSales(customerId),

                TargetVsAchievedPayment = _repo.GetPaymentTargetVsAchieved(customerId),
                TeamContributionPayment = _repo.GetPaymentTeamContribution(customerId),
                PartyContributionPayment = _repo.GetPaymentPartyContribution(customerId),

                TotalTargetPayment = _repo.GetTotalPaymentTarget(customerId),
                TotalAchievedPayment = _repo.GetTotalPaymentAchieved(customerId),
                TotalSalesPayment = _repo.GetTotalPaymentSales(customerId),

                // ✅ Accounting
                IncomeVsExpense = _repo.GetIncomeVsExpense(customerId),
                IncomeCategory = _repo.GetIncomeCategoryWise(customerId),
                ExpenseCategory = _repo.GetExpenseCategoryWise(customerId),

                TotalIncome = _repo.GetTotalIncome(customerId),
                TotalExpense = _repo.GetTotalExpense(customerId)

            };

            return View(vm);
        }

        public IActionResult Pricing()
        {
            var modules = _repo.GetModules();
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

    }
}
