using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IMainRepository
    {
        int GetTotalCustomers();
        List<News> GetAllNews();
    }
}
