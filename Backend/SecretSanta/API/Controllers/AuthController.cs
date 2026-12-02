using Microsoft.AspNetCore.Mvc;
using Model.Dtos.Requests.User;
using Model.Dtos.Responses.User;
using Services.Interfaces;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;
        public AuthController(IAuthService service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<LoginResponse> Login([FromQuery] LoginRequest request)
        {
            return await _service.Login(request);
        }
    }
}
