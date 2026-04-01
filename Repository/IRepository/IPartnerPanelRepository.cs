using WEBIXAProduct.Models;

namespace WEBIXAProduct.Repository.IRepository
{
    public interface IPartnerPanelRepository
    {
        Partner Login(string mobile, string password);
    }
}
