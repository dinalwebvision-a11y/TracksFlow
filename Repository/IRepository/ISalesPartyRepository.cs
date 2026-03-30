using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ISalesPartyRepository
    {
        List<SalesParty> GetAll();
        SalesParty GetById(int id);
        bool Insert(SalesParty model);
        bool Update(SalesParty model);
        bool Delete(int id);
    }

}
