using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ICustomerRepository
    {
        bool Register(Customer model);
        Customer Login(string mobile, string password);
        bool IsMobileExists(string mobile);

    }
}
