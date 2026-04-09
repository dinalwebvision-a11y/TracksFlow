using Microsoft.AspNetCore.Mvc;
using Razorpay.Api;
using System.Reflection;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class NewsController : Controller
    {
        private readonly INewsRepository _repo;

        public NewsController(INewsRepository repo)
        {
            _repo = repo;
        }

        public IActionResult News()
        {
            var list = _repo.GetAll();
            return View(list);
        }
        [HttpPost]
        public IActionResult CreateOrUpdate(News model)
        {
            if (model.NewsID == 0)
            {
                // Add new record
                model.NewsDate = DateTime.Now;
                _repo.Add(model);  // your repo Add method
            }
            else
            {
                // Update existing record
                var existing = _repo.GetById(model.NewsID);
                if (existing != null)
                {
                    existing.Title = model.Title;
                    existing.Description = model.Description;
                    _repo.Update(existing);  // your repo Update method
                }
            }

            TempData["Success"] = model.NewsID == 0 ? "News added successfully" : "News updated successfully";
            return RedirectToAction("News");
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            TempData["Success"] = "News Deleted successfully";

            return RedirectToAction("News");
        }
    }

}
