using Microsoft.AspNetCore.Mvc;

namespace WEBIXAProduct.Controllers
{
    public class MainController : Controller
    {
        public IActionResult Home()
        {
            return View();
        }
    }
}
