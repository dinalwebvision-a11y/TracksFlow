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
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            AccountVM vm = new AccountVM
                {
                    Account = new AccountModel(),
                    AccountList = _repo.GetIncomeAll(customerId),
                    TypeList = _repo.GetIncomeTypes(customerId)
                };

                return View(vm);
            }
        public IActionResult Edit(int id)
        {
            var data = _repo.GetById(id);

            if (data == null)
            {
                return NotFound();
            }

            return Json(data);
        }

        [HttpPost]
        public IActionResult Save(AccountVM vm)
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerID");

            if (customerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            vm.Account.CustomerID = customerId.Value;

            if (vm.Account.LogID == 0)
            {
                // INSERT
                _repo.Insert(vm.Account);
                TempData["Success"] = "Data added successfully!";
            }
            else
            {
                // UPDATE
                _repo.Update(vm.Account);
                TempData["Success"] = "Data updated successfully!";
            }

            return RedirectToAction("IncomeEntry");
        }


        public IActionResult ExpenseEntry()
        {
            int customerId = HttpContext.Session.GetInt32("CustomerID") ?? 0;

            AccountVM vm = new AccountVM
            {
                Account = new AccountModel(),
                AccountList = _repo.GetExpenseAll(customerId),
                TypeList = _repo.GetExpenseTypes(customerId)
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
            return RedirectToAction("ExpenseEntry");
        }
        public IActionResult Delete(int id)
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerID");

            if (customerId == null)
            {
                TempData["Error"] = "Session expired. Please login again.";
                return RedirectToAction("Login", "Account");
            }

            bool isDeleted = _repo.IncomeDelete(id, customerId.Value);

            if (isDeleted)
            {
                TempData["Success"] = "Record deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Unable to delete record.";
            }

            return RedirectToAction("IncomeEntry"); // your page name
        }

        public IActionResult ExpenseDelete(int id)
        {
            int? customerId = HttpContext.Session.GetInt32("CustomerID");

            if (customerId == null)
            {
                TempData["Error"] = "Session expired. Please login again.";
                return RedirectToAction("Login", "Account");
            }

            bool isDeleted = _repo.ExpenseDelete(id, customerId.Value);

            if (isDeleted)
            {
                TempData["Success"] = "Record deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Unable to delete record.";
            }

            return RedirectToAction("ExpenseEntry"); // your page name
        }

    }

}
