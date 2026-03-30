using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ITypeRepository
    {
        List<TypeModel> GetAll();
        TypeModel GetById(int id);
        void Insert(TypeModel model, int customerId);
        void Update(TypeModel model);
        string Delete(int id);   
            }

}
