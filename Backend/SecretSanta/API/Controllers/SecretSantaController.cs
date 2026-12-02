using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.Dtos.Responses.Employee;
using Services.Interfaces;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class SecretSantaController : ControllerBase
    {
        private readonly ISecretSantaService _service;
        public SecretSantaController(ISecretSantaService service)
        {
            _service = service;
        }
        [HttpPost]
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrator")]
        public async Task<EmployeeCreatedAccountsResponse> GenerateSecretSantaPairsAsync(IFormFile file)
        {
            return await _service.GenerateSecretSantaPairsAsync(file);
        }
        [HttpGet]
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrator")]
        public async Task<IActionResult> GetAdminDashboardStatsAsync()
        {
            var (totalEmployees, totalGeneratedLists) = await _service.GetAdminDashboardStatsAsync();

            return Ok(new { totalEmployees, totalGeneratedLists });
        }
    }
}
