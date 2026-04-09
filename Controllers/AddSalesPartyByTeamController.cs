using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class AddSalesPartyByTeamController : Controller
    {
        private readonly IAddSalesPartyByTeamRepository _repo;

        public AddSalesPartyByTeamController(IAddSalesPartyByTeamRepository repo)
        {
            _repo = repo;
        }
        public IActionResult TeamAddSalesParty()
        {
            string username = HttpContext.Session.GetString("UserName");
            //ViewBag.PartyList = _repo.GetPartyByUser(username);

            //var list = _repo.GetAll();
            return View();
        }

        [HttpPost]
        public IActionResult Save(SalesParty model)
        {
            int teamId = HttpContext.Session.GetInt32("TeamID") ?? 0;

            // fetch CustomerID from TblSalesTeam
            model.CustomerID = _repo.GetCustomerIdByTeam(teamId);

            // created by team member name
            model.CreatedBy = HttpContext.Session.GetString("UserName");

            _repo.Insert(model);
            TempData["Success"] = "Sales Party added successfully!";

            return RedirectToAction("TeamAddSalesParty");
        }


    }
}
