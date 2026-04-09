using Razorpay.Api;
using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IIncomeEntryRepository
    {
        List<TypeModel> GetIncomeTypes(int customerId);
        List<TypeModel> GetExpenseTypes(int customerId);
        void Insert(AccountModel model);
        bool Update(AccountModel model);
        AccountModel GetById(int id);
        List<AccountModel> GetIncomeAll(int customerid);
        List<AccountModel> GetExpenseAll(int customerid);
        bool IncomeDelete(int logId, int customerId);
        bool ExpenseDelete(int logId, int customerId);
    }
}
