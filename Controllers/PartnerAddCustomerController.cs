using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class PartnerAddCustomerController : Controller
    {
        private readonly IPartnerAddCustomerReository _repo;

        public PartnerAddCustomerController(IPartnerAddCustomerReository repo)
        {
            _repo = repo;
        }

        // 🔹 GET: Add Customer
        public IActionResult PartnerAddCustomer()
        {
            int partnerId = HttpContext.Session.GetInt32("PartnerID") ?? 0;

            CustomerPageVM vm = new CustomerPageVM();
            vm.CustomerList = _repo.GetCustomersByPartner(partnerId);

            ViewBag.StateList = _repo.GetStates();
            vm.ModuleList = _repo.GetModules(); // NEW

            return View(vm);
        }


        // 🔹 POST: Add Customer
        [HttpPost]
        public IActionResult PartnerAddCustomer(CustomerPageVM vm)
        {
            int partnerId = HttpContext.Session.GetInt32("PartnerID") ?? 0;


            if (partnerId == 0)
                return RedirectToAction("Login", "Account");

            // ✅ CHECK DUPLICATE
            if (_repo.IsMobileExists(vm.Customer.MobileNumber))
            {
                TempData["Error"] = "Mobile number already exists";
                ViewBag.StateList = _repo.GetStates();
                vm.CustomerList = _repo.GetCustomersByPartner(partnerId);

                return RedirectToAction("PartnerAddCustomer"); // redirect instead of View
            }


            _repo.Insert(vm.Customer, partnerId);
            ViewBag.StateList = _repo.GetStates();

            TempData["Success"] = "Customer Add Successfully ";

            // reload list after insert
            vm.CustomerList = _repo.GetCustomersByPartner(partnerId);

            // clear form
            vm.Customer = new Customer();


            return RedirectToAction("PartnerAddCustomer");


        }

        [HttpPost]
        public IActionResult CreateCustomer(CustomerPageVM vm)
        {
            int partnerId = HttpContext.Session.GetInt32("PartnerID") ?? 0;

            if (vm.Customer == null)
            {
                return Json(new { success = false, message = "Invalid data" });
            }

            if (_repo.IsMobileExists(vm.Customer.MobileNumber))
            {
                return Json(new { success = false, message = "Mobile already exists" });
            }

            int customerId = _repo.Insert(vm.Customer, partnerId);

            return Json(new
            {
                success = true,
                customerId = customerId
            });
        }


        [HttpPost]
        public IActionResult SaveTopup(int customerId, int moduleId, string planType, string orderId, string paymentId)
        {
            var module = _repo.GetModuleById(moduleId);

            DateTime expiry = planType == "Yearly"
                ? DateTime.Now.AddYears(1)
                : DateTime.Now.AddMonths(1);

            _repo.InsertTopup(new Topup
            {
                CustomerID = customerId,
                ModuleID = moduleId,
                TopupType = module.ModuleName,
                ExpiredDate = expiry,
                OrderID = orderId,
                TransactionID = paymentId
            });

            return Json(new { success = true });
        }

        [HttpPost]
        public IActionResult ValidateCoupon(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return Json(new
                {
                    valid = false,
                    message = "Coupon code is required"
                });
            }

            var coupon = _repo.GetCoupon(code);

            if (coupon == null)
            {
                return Json(new
                {
                    valid = false,
                    message = "Invalid or expired coupon"
                });
            }

            return Json(new
            {
                valid = true,
                discount = coupon.Discount,
                couponName = coupon.CouponName
            });
        }

    }
}
