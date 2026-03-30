using Microsoft.AspNetCore.Mvc.Rendering;
using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IPaymentTargetRepository
    {
        List<PaymentTarget> GetAll(int customerId);
        bool Insert(PaymentTarget model, int customerId, string ip);

        List<SelectListItem> GetTeams(int customerId);
        List<SelectListItem> GetMonths();
        List<SelectListItem> GetYears();
    }
}
