using VendifyIntegration.Models;
using VendifyIntegration.Logic.Implementation;

namespace VendifyIntegration.Logic.Interface
{
    public interface IVendifyLogic
    {
        Task<LoginResponseModel> LoginHandler(LoginModel request);
        Task<MyStoreResponseModel> GetMyStoreHandler(string token);
    }
}
