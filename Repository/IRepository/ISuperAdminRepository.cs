using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ISuperAdminRepository
    {
        SuperAdmin Login(string username, string password);
    }
}
