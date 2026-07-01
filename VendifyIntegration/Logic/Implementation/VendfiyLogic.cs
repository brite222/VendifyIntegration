using VendifyIntegration.Models;
using VendifyIntegration.Logic.Interface;
using VendifyIntegration.Helper.Utilities;
using Newtonsoft.Json;
namespace VendifyIntegration.Logic.Implementation
{
    public class VendfiyLogic: IVendifyLogic
    {
        private readonly IVendifyService _vendifyService;
    
        public VendfiyLogic(IVendifyService vendifyService)
        {
            _vendifyService = vendifyService;
        }

        public async Task<LoginResponseModel> LoginHandler(LoginModel request)
        {
           ApiResponseModel apiResponse = await _vendifyService.LoginFacAsync(request);
            if (apiResponse.StatusCode ==200)
                return JsonConvert.DeserializeObject<LoginResponseModel>(apiResponse.Body);
            return null;
        }

        public async Task<MyStoreResponseModel> GetMyStoreHandler(string token)
        { 
            ApiResponseModel apiResponse = await _vendifyService.GetMyStoreFacAsync(token);

            Console.WriteLine($"Status Code = {apiResponse.StatusCode}");
            Console.WriteLine($"Response Body = {apiResponse.Body}");

            if (apiResponse.StatusCode == 200)
            { 
                var response = JsonConvert.DeserializeObject<MyStoreApiResponseModel>(apiResponse.Body);
                return response.Data;

            }
            return null;


        }

       
    }
}
