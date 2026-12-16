using System.Linq.Expressions;
using ingestion_api.Models;
using ingestion_api.Models.Customers;
using ingestion_api.Models.Items;
using ingestion_api.Models.SalesReps;
using Microsoft.EntityFrameworkCore;

namespace ingestion_api.Services
{
    public class GetSalesReps<TContext>
        where TContext : BaseDbContext
    {
        private readonly TContext _db;
        private readonly ICacheService _cacheService;

        public GetSalesReps(TContext db, ICacheService cacheService)
        {
            _db = db;
            _cacheService = cacheService;
        }

        public async Task<GetSalesRepsResponse> Handle(
            string prefix,
            GetSalesRepsRequest request,
            CancellationToken ct
        )
        {
            var version = await _cacheService.GetAsync<long>($"{prefix}:sales-rep:version");
            var key = $"{prefix}:v{version}:" + CacheKeys.GetSalesReps(request);
            var cachedResponse = await _cacheService.GetAsync<GetSalesRepsResponse>(key);
            if (cachedResponse != null)
            {
                return cachedResponse;
            }
            var query = _db.SalesReps.AsNoTracking().AsQueryable();
            if (!string.IsNullOrEmpty(request.Query))
            {
                var search = request.Query.Trim().ToLowerInvariant();

                query = query.Where(q =>
                    q.Id.ToLower().Contains(search) || q.Name.ToLower().Contains(search)
                );
            }
            Expression<Func<SalesRep, string?>> keySelector = (
                request.OrderBy ?? ""
            ).ToLowerInvariant() switch
            {
                "name" => q => q.Name,
                "address" => q => q.Address,
                "province" => q => q.Province,
                "phone" => q => q.Phone,
                _ => q => q.Id,
            };

            var ordered = request.Descending
                ? query.OrderByDescending(keySelector)
                : query.OrderBy(keySelector);

            query = ordered.ThenBy(q => q.Id);

            var total = await query.CountAsync(ct);
            var salesReps = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var response = new GetSalesRepsResponse
            {
                SalesReps = salesReps,
                Total = total,
                Page = request.Page,
            };

            await _cacheService.SetAsync(key, response, TimeSpan.FromMinutes(5));

            return response;
        }
    }
}
