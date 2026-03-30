using Microsoft.AspNetCore.Mvc.Rendering;
using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ICustomerRepository
    {
        bool Register(Customer model);
        List<SelectListItem> GetStates();
        Customer Login(string mobile, string password);
        bool IsMobileExists(string mobile);

    }
}
