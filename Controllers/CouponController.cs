using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class CouponController : Controller
    {
        private readonly ICouponRepository _repo;

        public CouponController(ICouponRepository config)
        {
            _repo = config;
        }

        public IActionResult Coupon()
        {
            var list = _repo.GetAll();
            return View(list);
        }

        [HttpPost]
        public IActionResult Save(Coupon c)
        {
            _repo.Save(c);
            if (c.CouponID == 0)
                TempData["Success"] = "Coupon added successfully!";
            else
                TempData["Success"] = "Coupon updated successfully!";


            return RedirectToAction("Coupon");
        }

        public IActionResult Edit(int id)
        {
            var data = _repo.GetById(id);
            return Json(data);
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            TempData["Success"] = "Coupon deleted successfully!";

            return RedirectToAction("Coupon");
        }
    }

}
