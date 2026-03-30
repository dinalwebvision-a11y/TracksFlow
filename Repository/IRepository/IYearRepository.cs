using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IYearRepository
    {
        List<Year> GetAll();
        void Save(Year y);
        Year GetById(int id);
        void Delete(int id);
    }
}
