using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model.SearchObjects;
using Model.Utilities;
using Services.Interfaces;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class BaseController<TEntity, TSearch, TInsert, TUpdate> : ControllerBase where TEntity : class where TSearch : BaseSearchObject where TInsert : class where TUpdate : class
    {
        protected readonly IBaseService<TEntity, TSearch, TInsert, TUpdate> _service;

        public BaseController(IBaseService<TEntity, TSearch, TInsert, TUpdate> service)
        {
            _service = service;
        }
        [HttpGet]
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrator,Employee")]
        public virtual async Task<PageResultObject<TEntity>> Get([FromQuery] TSearch? search = null)
        {
            return await _service.Get(search);
        }
        [HttpPost]
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrator,Employee")]
        public virtual async Task<TEntity> Insert([FromBody] TInsert request)
        {
            return await _service.Insert(request);
        }
        [HttpGet("{id}")]
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrator,Employee")]
        public virtual async Task<TEntity> GetById(int id)
        {
            return await _service.GetById(id);
        }
        [HttpDelete("{id}")]
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrator,Employee")]
        public virtual async Task<IEnumerable<TEntity>> Delete(int id)
        {
            return await _service.Delete(id);
        }
        [HttpPut("{id}")]
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Administrator,Employee")]
        public virtual async Task<TEntity> Update(int id, [FromBody] TUpdate request)
        {
            return await _service.Update(id, request);
        }
    }
}
