using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class TargetController : Controller
    {
        private readonly ITargetRepository _repo;

        public TargetController(ITargetRepository repo)
        {
            _repo = repo;
        }

        public IActionResult TargettoTeam()
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            ViewBag.TeamList = _repo.GetTeams(customerId);
            ViewBag.MonthList = _repo.GetMonths();
            ViewBag.YearList = _repo.GetYears();

            var data = _repo.GetAll(customerId);

            return View(data);
        }

        [HttpPost]
        public IActionResult Save(Target model)
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;
            string ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            bool result = _repo.Insert(model, customerId, ip);

            if (!result)
            {
                TempData["Error"] = "Target already exists for this Team, Month, and Year!";
                return RedirectToAction("TargettoTeam");
            }

            TempData["Success"] = "Target Added Successfully";
            return RedirectToAction("TargettoTeam");
        }

    }

}
