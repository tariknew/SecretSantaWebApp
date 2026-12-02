using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.SearchObjects;
using Model.Utilities;
using Services.Interfaces;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class SecretSantaPairController : BaseController<Model.Entities.SecretSantaPair, AdministratorSearchObject, object, object>
    {
        private readonly ISecretSantaPairService _secretSantaPairService;

        public SecretSantaPairController(ISecretSantaPairService secretSantaPairService) : base(secretSantaPairService)
        {
            _secretSantaPairService = secretSantaPairService;
        }
        [HttpGet]
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrator")]
        public override async Task<PageResultObject<Model.Entities.SecretSantaPair>> Get([FromQuery] AdministratorSearchObject? search = null)
        {
            return await _service.Get(search);
        }
        [HttpGet]
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Employee")]
        public async Task<Model.Entities.SecretSantaPair?> GetReceiverAsync(int employeeId)
        {
            return await _secretSantaPairService.GetReceiverAsync(employeeId);
        }
    }
}
