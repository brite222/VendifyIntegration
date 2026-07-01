using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VendifyIntegration.Logic.Interface;
using VendifyIntegration.Models;

namespace VendifyIntegration.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendifyController : ControllerBase
    {
        private readonly IVendifyLogic _vendifyLogic;
        public VendifyController(IVendifyLogic vendifyLogic)
        {
            _vendifyLogic = vendifyLogic;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login( LoginModel request)
        {
           LoginResponseModel loginResponse = await _vendifyLogic.LoginHandler(request);
            
                return Ok(loginResponse);
           
        }
        [HttpGet("MyStore")]
        public async Task<IActionResult> MyStore([FromHeader(Name = "Authorization")] string token)
        {
            if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                token = token.Substring("Bearer ".Length).Trim();
            }
            MyStoreResponseModel myStoreResponse = await _vendifyLogic.GetMyStoreHandler(token);
            return Ok(myStoreResponse);


        }
    }
}
