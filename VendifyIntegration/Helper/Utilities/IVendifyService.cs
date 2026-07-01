using VendifyIntegration.Models;
namespace VendifyIntegration.Helper.Utilities
{
    public interface IVendifyService
    {
        Task<ApiResponseModel> LoginFacAsync(LoginModel request);
        Task<ApiResponseModel> GetMyStoreFacAsync(string token);
    }
}
