using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IUpdateCustomerRepository
    {
        void UpdateCustomer(Customer c);
        Customer GetById(int id);
        List<State> GetStates();
    }
}
