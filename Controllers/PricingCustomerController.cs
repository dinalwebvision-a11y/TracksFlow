using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class PricingCustomerController : Controller
    {
        private readonly ICustomerRepository _repo;

        public PricingCustomerController(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public IActionResult CustomerPurchase()
        {
            int customerId = Convert.ToInt32(HttpContext.Session.GetInt32("CustomerID"));

            var modules = _repo.GetModulesWithFeatures();
            var purchased = _repo.GetCustomerModules(customerId);

            ViewBag.PurchasedModules = purchased;

            return View(modules);
        }

        [HttpPost]
        public IActionResult CreateOrderMulti([FromBody] MultiOrderRequest model)
        {
            var modules = _repo.GetModules()
                .Where(x => model.moduleIds.Contains(x.ModuleID))
                .ToList();

            decimal totalAmount = 0;

            foreach (var m in modules)
            {
                totalAmount += (model.plan == "yearly") ? m.Yearly : m.Price;
            }

            int amountInPaise = (int)(totalAmount * 100);

            RazorpayClient client = new RazorpayClient("rzp_test_CUDDI9GBKazdCU", "yjKGsGpMM2aaXbbhFTktbt2B");

            Dictionary<string, object> options = new Dictionary<string, object>();
            options.Add("amount", amountInPaise);
            options.Add("currency", "INR");
            options.Add("receipt", "ord_" + DateTime.Now.Ticks);

            Order order = client.Order.Create(options);

            return Json(new
            {
                orderId = order["id"].ToString(),
                amount = amountInPaise,
                key = "rzp_test_CUDDI9GBKazdCU",
                moduleIds = model.moduleIds,
                plan = model.plan
            });
        }

        [HttpPost]
        public IActionResult VerifyPayment([FromBody] PaymentsVM model)
        {
            try
            {
                int customerId = Convert.ToInt32(HttpContext.Session.GetInt32("CustomerID"));
                string ip = HttpContext.Connection.RemoteIpAddress?.ToString();

                // ✅ Signature verification (IMPORTANT)
                string key = "rzp_test_CUDDI9GBKazdCU";
                string secret = "yjKGsGpMM2aaXbbhFTktbt2B";

                var attributes = new Dictionary<string, string>();
                attributes.Add("razorpay_payment_id", model.razorpay_payment_id);
                attributes.Add("razorpay_order_id", model.razorpay_order_id);
                attributes.Add("razorpay_signature", model.razorpay_signature);

                Utils.verifyPaymentSignature(attributes); // correct method

                // ✅ Save modules
                //foreach (var moduleId in model.moduleIds)
                //{
                //    _repo.ActivateModule(
                //        customerId,
                //        moduleId,
                //        model.plan,
                //        model.razorpay_order_id,
                //        model.razorpay_payment_id,
                //        ip
                //    );
                //}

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

    }

}
