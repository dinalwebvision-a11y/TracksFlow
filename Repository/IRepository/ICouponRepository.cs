using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ICouponRepository
    {
        List<Coupon> GetAll();
        void Save(Coupon c);
        Coupon GetById(int id);
        void Delete(int id);

        void UpdateExpiredCoupons();
    }
}
