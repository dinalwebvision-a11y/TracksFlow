using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IProductRepository
    {
        List<Product> GetAll(int customerId);

        void Add(Product p);
        void Update(Product p);
        void Delete(int id);
        Product GetById(int id);
    }
}
