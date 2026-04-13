using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IPartnerAddCustomerReository
    {
        List<State> GetStates();
        int Insert(Customer model, int partnerId);
        List<Customer> GetCustomersByPartner(int partnerId);
        bool IsMobileExists(string mobile);

        // NEW
        List<Module> GetModules();
        Module GetModuleById(int moduleId);
        Coupon GetCoupon(string code);

        void InsertTopup(Topup t);

    }
}
