using Database.Context;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Model.SearchObjects;
using Services.Interfaces;

namespace Services.Services
{
    public class SecretSantaPairService : BaseService<Model.Entities.SecretSantaPair, Database.Entities.SecretSantaPair, AdministratorSearchObject, object, object>, ISecretSantaPairService
    {
        public SecretSantaPairService(SSContext context, IMapper mapper) : base(context, mapper) { }

        public override IQueryable<Database.Entities.SecretSantaPair> AddFilter(AdministratorSearchObject search, IQueryable<Database.Entities.SecretSantaPair> query)
        {
            if (search?.SecretSantaListCreatedAt is DateTime selected)
            {
                var start = selected.Date;
                var end = start.AddDays(1);

                if (search.IncludeTime)
                {
                    start = selected.Date
                        .AddHours(selected.Hour)
                        .AddMinutes(selected.Minute);

                    end = start.AddMinutes(1);
                }

                query = query.Where(pair =>
                    pair.SecretSantaList.CreatedAt >= start &&
                    pair.SecretSantaList.CreatedAt < end);
            }
            if (search?.SecretSantaListId != null)
            {
                query = query.Where(x => x.SecretSantaListId == search.SecretSantaListId);
            }
            if (!string.IsNullOrEmpty(search?.FullName))
            {
                query = query.Where(pair =>
                pair.Giver.FullName.Contains(search.FullName) ||
                (pair.Receiver != null && pair.Receiver.FullName.Contains(search.FullName)));
            }
            if (search?.PairsWithoutReceiver == true)
            {
                query = query.Where(pair => pair.ReceiverId == null);
            }

            query = ApplyInclude(search, query);

            return query;
        }

        public async Task<Model.Entities.SecretSantaPair?> GetReceiverAsync(int employeeId)
        {
            var result = await _context.SecretSantaPairs
                .Include(x => x.Giver)
                .Include(x => x.Receiver)
                .Where(x => x.GiverId == employeeId)
                .OrderByDescending(x => x.SecretSantaListId)
                .FirstOrDefaultAsync();

            var mapped = _mapper.Map<Model.Entities.SecretSantaPair>(result);

            return mapped;
        }

        private IQueryable<Database.Entities.SecretSantaPair> ApplyInclude(AdministratorSearchObject search, IQueryable<Database.Entities.SecretSantaPair> query)
        {
            query = query
                .Include(x => x.SecretSantaList)
                .Include(x => x.Giver)
                .Include(x => x.Receiver);

            return query;
        }
    }
}
