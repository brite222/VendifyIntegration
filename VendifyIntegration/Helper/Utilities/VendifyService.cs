using VendifyIntegration.Models;
using VendifyIntegration.Services.Interface;
namespace VendifyIntegration.Helper.Utilities
{
    public class VendifyService : IVendifyService
    {
        private readonly IConfiguration _configuration;
        private readonly string _baseURL;
        private readonly ICustomService _customService;

        public VendifyService(IConfiguration configuration, ICustomService customService)
        {
            _configuration = configuration;
            _baseURL = _configuration.GetValue<string>("BaseAPI:BaseUrl");
            _customService = customService;
        }

        public async Task<ApiResponseModel> LoginFacAsync(LoginModel request)
        {
            return await _customService.MakeHttpCall(request, _baseURL, "api/v1/Auth/login", HttpMethod.Post);
        }

        public async Task<ApiResponseModel> GetMyStoreFacAsync(string token)
        {
            Dictionary<string, string> headers = new Dictionary<string, string>()
            {
                { "Authorization", $"Bearer {token}" }
            };
            return await _customService.MakeHttpCall(null, _baseURL, "api/v1/Stores/my-store", HttpMethod.Get, headers);

        }
    }
}