using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IIncomeEntryRepository
    {
        List<TypeModel> GetIncomeTypes();
        List<TypeModel> GetExpenseTypes();
        void Insert(AccountModel model);
        bool Update(AccountModel model);
        AccountModel GetById(int id);
        List<AccountModel> GetIncomeAll();
        List<AccountModel> GetExpenseAll();
        bool IncomeDelete(int logId, int customerId);
        bool ExpenseDelete(int logId, int customerId);
    }
}
