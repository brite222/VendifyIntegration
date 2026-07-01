using VendifyIntegration.Services.Implementation;
using VendifyIntegration.Models;
namespace VendifyIntegration.Services.Interface

{
    public interface ICustomService
    {
        Task<ApiResponseModel> MakeHttpCall(object request, string baseURL, string requestURL, HttpMethod method, Dictionary<string, string> headers = null);
    }
}
