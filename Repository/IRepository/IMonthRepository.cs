using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IMonthRepository
    {
        List<Month> GetAll();
        void Save(Month m);
        Month GetById(int id);
        void Delete(int id);
    }
}
