using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class SuperAdminController : Controller
    {
        private readonly ISuperAdminRepository _repo;

        public SuperAdminController(ISuperAdminRepository repo)
        {
            _repo = repo;
        }
        [HttpGet]
        [Route("GROW")]
        public IActionResult GROW()
        {
            return View();
        }

        [HttpPost]
        [Route("GROW")]

        public IActionResult GROW(string UserName, string UserPassword)
        {
            var user = _repo.Login(UserName, UserPassword);

            if (user != null)
            {
                HttpContext.Session.SetString("UserName", user.UserName);

                return RedirectToAction("SuperAdminDashBoard", "SuperAdmin");
            }
            else
            {
                ViewBag.Error = "Only SuperAdmin can login or invalid credentials";
                return View();
            }
        }

        public IActionResult SuperAdminDashBoard()
        {
            return View();
        }

    }
}
