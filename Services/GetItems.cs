using System.Linq.Expressions;
using ingestion_api.Models;
using ingestion_api.Models.Items;
using Microsoft.EntityFrameworkCore;

namespace ingestion_api.Services
{
    public class GetItems
    {
        private readonly TkDbContext _db;
        private readonly ICacheService _cacheService;

        public GetItems(TkDbContext db, ICacheService cacheService)
        {
            _db = db;
            _cacheService = cacheService;
        }

        public async Task<GetItemsResponse> Handle(
            string prefix,
            GetItemsRequest request,
            CancellationToken ct
        )
        {
            var version = await _cacheService.GetAsync<long>("item:version");
            var key = $"{prefix}:v{version}:" + CacheKeys.GetItems(request);
            var cachedResponse = await _cacheService.GetAsync<GetItemsResponse>(key);
            if (cachedResponse != null)
            {
                return cachedResponse;
            }
            var query = _db.Items.AsNoTracking().AsQueryable();
            if (!string.IsNullOrEmpty(request.Query))
            {
                var search = request.Query.Trim().ToLowerInvariant();

                query = query.Where(q =>
                    q.Code.ToLower().Contains(search) || q.Name.ToLower().Contains(search)
                );
            }
            if (!string.IsNullOrEmpty(request.Type))
            {
                query = query.Where(q => q.Type.Contains(request.Type));
            }
            if (!string.IsNullOrEmpty(request.Brand))
            {
                query = query.Where(q => q.Brand.Contains(request.Brand));
            }
            Expression<Func<Item, string>> keySelector = (
                request.OrderBy ?? ""
            ).ToLowerInvariant() switch
            {
                "name" => q => q.Name,
                "type" => q => q.Type,
                "brand" => q => q.Brand,
                _ => q => q.Code,
            };

            var ordered = request.Descending
                ? query.OrderByDescending(keySelector)
                : query.OrderBy(keySelector);

            query = ordered.ThenBy(q => q.Id);

            var total = await query.CountAsync(ct);
            var items = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var response = new GetItemsResponse
            {
                Items = items,
                Total = total,
                Page = request.Page,
            };

            await _cacheService.SetAsync(key, response, TimeSpan.FromMinutes(5));

            return new GetItemsResponse
            {
                Items = items,
                Total = total,
                Page = request.Page,
            };
        }
    }
}
