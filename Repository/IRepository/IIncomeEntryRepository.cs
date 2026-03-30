using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IIncomeEntryRepository
    {
        List<TypeModel> GetTypes();
        void Insert(AccountModel model);
        List<AccountModel> GetAll();
    }
}
