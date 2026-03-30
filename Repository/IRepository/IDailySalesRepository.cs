using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IDailySalesRepository
    {
        bool Insert(SalesLog model);
        List<SalesLog> GetAll();
    }
}
