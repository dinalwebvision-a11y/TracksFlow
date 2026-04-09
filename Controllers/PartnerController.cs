using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class PartnerController : Controller
    {
        private readonly IPartnerRepository _repo;

        public PartnerController(IPartnerRepository partner)
        {
            _repo = partner;
        }

        public IActionResult Partner()
        {
            return View(_repo.GetAll());
        }

        [HttpPost]
        public IActionResult Save(Partner p)
        {
            string result = _repo.Save(p);

            if (result == "Mobile number already in use")
            {
                TempData["Error"] = result;
                return RedirectToAction("Partner");
            }

            TempData["Success"] = p.PartnerID == 0
                ? "Partner added successfully!"
                : "Partner updated successfully!";

            return RedirectToAction("Partner");
        }


        public IActionResult Edit(int id)
        {
            return Json(_repo.GetById(id));
        }

        public IActionResult Delete(int id)
        {
            _repo.Delete(id);
            TempData["Success"] = "Partner deleted successfully!";
            return RedirectToAction("Partner");
        }
    }

}
