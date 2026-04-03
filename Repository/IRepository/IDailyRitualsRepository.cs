using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IDailyRitualsRepository
    {
        List<DailyRitualsCustomer> GetAll();
        DailyRitualsCustomer GetById(int id);
        List<DailyRitualsCustomer> GetByCustomer(int customerId);
        void Insert(DailyRitualsCustomer model);
        void Update(DailyRitualsCustomer model);
        void Delete(int id);
        void UpdateTaskStatus(int logId, bool isCompleted);
        void UpdateSummary(int logId);
        void InsertDailyTasks();
    }

}
