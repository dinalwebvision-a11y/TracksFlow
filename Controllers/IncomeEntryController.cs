using Microsoft.AspNetCore.Mvc;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Controllers
{
    public class IncomeEntryController : Controller
    {
        
            private readonly IIncomeEntryRepository _repo;

            public IncomeEntryController(IIncomeEntryRepository repo)
            {
                _repo = repo;
            }

            public IActionResult IncomeEntry()
            {
                AccountVM vm = new AccountVM
                {
                    Account = new AccountModel(),
                    AccountList = _repo.GetAll(),
                    TypeList = _repo.GetTypes()
                };

                return View(vm);
            }

        [HttpPost]
        public IActionResult Save(AccountVM vm)
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerID");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account"); // safety
            }

            vm.Account.CustomerID = customerId.Value;

            _repo.Insert(vm.Account);

            TempData["Success"] = "Data added successfully!";
            return RedirectToAction("IncomeEntry");
        }

        public IActionResult ExpenseEntry()
        {
            AccountVM vm = new AccountVM
            {
                Account = new AccountModel(),
                AccountList = _repo.GetAll(),
                TypeList = _repo.GetTypes()
            };

            return View(vm);
        }


        [HttpPost]
        public IActionResult ExpenseSave(AccountVM vm)
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerID");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account"); // safety
            }

            vm.Account.CustomerID = customerId.Value;

            _repo.Insert(vm.Account);

            TempData["Success"] = "Data added successfully!";
            return RedirectToAction("IncomeEntry");
        }
    }

}
