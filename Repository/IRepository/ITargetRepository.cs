using Microsoft.AspNetCore.Mvc.Rendering;
using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface ITargetRepository
    {
        List<Target> GetAll(int customerId);
        bool Insert(Target model, int customerId, string ip);

        List<SelectListItem> GetTeams(int customerId);
        List<SelectListItem> GetMonths();
        List<SelectListItem> GetYears();
    }


}
