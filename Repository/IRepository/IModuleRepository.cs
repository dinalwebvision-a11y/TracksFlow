using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IModuleRepository
    {
        List<Module> GetAll();
        void Save(Module m);
        Module GetById(int id);
        void Delete(int id);
    }
}
