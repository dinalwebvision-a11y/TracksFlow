using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ITypeRepository
    {
        List<TypeModel> GetAll(int customerId);
        TypeModel GetById(int id);
        bool Insert(TypeModel model, int customerId);
        void Update(TypeModel model);
        string Delete(int id);   
            }

}
