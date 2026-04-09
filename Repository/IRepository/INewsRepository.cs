using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface INewsRepository
    {
        List<News> GetAll();
        News GetById(int id);
        void Add(News news);
        void Update(News news);
        void Delete(int id);
    }

}
