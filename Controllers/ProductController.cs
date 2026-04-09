using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _repo;

        public ProductController(IProductRepository repo)
        {
            _repo = repo;
        }

        public IActionResult ProductAdd()
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            var list = _repo.GetAll(customerId);
            return View(list);
        }

        [HttpPost]
        public IActionResult Save(Product p)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;
            p.CustomerID = customerId;

            if (p.ProductID == 0)
            {
                _repo.Add(p);
                TempData["Success"] = "Product Add Successfully ";

            }
            else
            {
                _repo.Update(p);
                TempData["Success"] = "Product Updated Successfully ";

            }

            return RedirectToAction("ProductAdd");
        }

        public IActionResult Edit(int id)
        {
            var data = _repo.GetById(id);
            return Json(data);
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            TempData["Success"] = "Product Deleted Successfully ";

            return RedirectToAction("ProductAdd");
        }
    }

}
