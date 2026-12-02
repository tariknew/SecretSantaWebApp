using Model.SearchObjects;
using Model.Utilities;

namespace Services.Interfaces
{
    public interface IBaseService<TEntity, TSearch, TInsert, TUpdate> where TEntity : class where TSearch : BaseSearchObject where TInsert : class where TUpdate : class
    {
        Task<PageResultObject<TEntity>> Get(TSearch? searchObject = null);
        Task<IEnumerable<TEntity>> Delete(int id);
        Task<TEntity> GetById(int id);
        Task<TEntity> Insert(TInsert request);
        Task<TEntity> Update(int id, TUpdate request);
    }
}
