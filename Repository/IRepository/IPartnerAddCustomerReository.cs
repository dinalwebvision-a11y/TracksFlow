using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IPartnerAddCustomerReository
    {
        List<State> GetStates();
        void Insert(Customer model);
    }
}
