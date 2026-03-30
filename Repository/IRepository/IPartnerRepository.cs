using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IPartnerRepository
    {
        List<Partner> GetAll();
        void Save(Partner p);
        Partner GetById(int id);

        void Delete(int id);
    }
}
