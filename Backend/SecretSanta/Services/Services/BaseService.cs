using Database.Context;
using MapsterMapper;
using Model.SearchObjects;
using Model.Utilities;
using Services.Interfaces;

namespace Services.Services
{
    public class BaseService<TEntity, TDbEntity, TSearch, TInsert, TUpdate> : IBaseService<TEntity, TSearch, TInsert, TUpdate> where TEntity : class where TDbEntity : class where TSearch : BaseSearchObject where TInsert : class where TUpdate : class
    {
        protected readonly SSContext _context;
        protected readonly IMapper _mapper;

        public BaseService(SSContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public virtual async Task<PageResultObject<TEntity>> Get(TSearch searchObject = null)
        {
            var query = _context.Set<TDbEntity>().AsQueryable();

            query = AddFilter(searchObject, query);

            int count = query.Count();

            if (searchObject?.PageNumber.HasValue == true && searchObject?.PageSize.HasValue == true)
            {
                query = query.Skip(searchObject.PageNumber.Value * searchObject.PageSize.Value).Take(searchObject.PageSize.Value);
            }

            var result = _mapper.Map<List<TEntity>>(query.ToList());

            PageResultObject<TEntity> pagedResult = new PageResultObject<TEntity>
            {
                ResultList = result,
                Count = count
            };

            return pagedResult;
        }
        public virtual async Task<TEntity> Insert(TInsert request)
        {
            var set = _context.Set<TDbEntity>();
            TDbEntity entity = _mapper.Map<TDbEntity>(request);
            set.Add(entity);
            _context.SaveChanges();
            return _mapper.Map<TEntity>(entity);
        }
        public virtual async Task<IEnumerable<TEntity>> Delete(int id)
        {
            var set = _context.Set<TDbEntity>();
            TDbEntity entity = _context.Set<TDbEntity>().Find(id);

            if (entity == null)
            {
                throw new UserException($"Object with specified '{id}' does not exist!");
            }

            set.Remove(entity);
            _context.SaveChanges();

            return _mapper.Map<List<TEntity>>(entity);
        }
        public virtual async Task<TEntity> Update(int id, TUpdate request)
        {
            var entity = _context.Set<TDbEntity>().Find(id);

            if (entity == null)
            {
                throw new UserException($"Object with specified '{id}' does not exist!");
            }

            _mapper.Map(request, entity);
            _context.SaveChanges();
            return _mapper.Map<TEntity>(entity);
        }
        public virtual async Task<TEntity> GetById(int id)
        {
            var item = _context.Set<TDbEntity>().Find(id);

            if (item == null)
            {
                throw new UserException($"Object with specified '{id}' does not exist!");
            }

            return _mapper.Map<TEntity>(item);
        }
        public virtual IQueryable<TDbEntity> AddFilter(TSearch search, IQueryable<TDbEntity> query)
        {
            return query;
        }
    }
}
