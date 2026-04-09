using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class MainController : Controller
    {

        private readonly IMainRepository _repo;

        public MainController(IMainRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Home()
        {
            int totalCustomers = _repo.GetTotalCustomers(); // Using repo
            ViewBag.TotalCustomers = totalCustomers;

            var newsList = _repo.GetAllNews(); // Make sure GetAllNews() exists in your repo
            ViewBag.NewsTitles = newsList;

            return View();
        }


    }
}
