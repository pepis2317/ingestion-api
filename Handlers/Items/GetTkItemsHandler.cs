using System.Linq.Expressions;
using ingestion_api.Models;
using ingestion_api.Models.Items;
using ingestion_api.Services;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ingestion_api.Handlers.Items
{
    public class GetTkItemsHandler : IRequestHandler<GetTkItemsRequest, GetItemsResponse>
    {
        private readonly TkDbContext _db;
        private readonly ICacheService _cacheService;

        public GetTkItemsHandler(TkDbContext db, ICacheService cacheService)
        {
            _db = db;
            _cacheService = cacheService;
        }

        public async ValueTask<GetItemsResponse> Handle(
            GetTkItemsRequest request,
            CancellationToken cancellationToken
        )
        {
            var key = CacheKeys.GetItems(request);

            var cachedItemsResponse = await _cacheService.GetAsync<ItemsResponseCache>(key);
            if (cachedItemsResponse != null)
            {
                var itemKeys = cachedItemsResponse.Ids.ConvertAll(id => $"item:{id}");
                var cached = await _cacheService.GetManyAsync<Item>(itemKeys);

                var missingIds = cachedItemsResponse
                    .Ids.Where(id => !cached.ContainsKey($"item:{id}"))
                    .ToList();

                if (missingIds.Count > 0)
                {
                    var fromDb = await _db
                        .Items.AsNoTracking()
                        .Where(i => missingIds.Contains(i.Id))
                        .ToListAsync(cancellationToken);

                    await _cacheService.SetManyAsync(
                        fromDb.Select(i => KeyValuePair.Create($"item:{i.Id}", i)),
                        TimeSpan.FromHours(1)
                    );

                    foreach (var item in fromDb)
                    {
                        cached[$"item:{item.Id}"] = item;
                    }
                }

                var itemsResult = cachedItemsResponse
                    .Ids.Select(id => cached.GetValueOrDefault($"item:{id}"))
                    .Where(i => i != null)
                    .Select(i => i!)
                    .ToList();

                return new GetItemsResponse
                {
                    Items = itemsResult,
                    Page = cachedItemsResponse.Page,
                    Total = cachedItemsResponse.Total,
                };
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

            var total = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            await _cacheService.SetManyAsync(
                items.Select(i => KeyValuePair.Create($"item:{i.Id}", i)),
                TimeSpan.FromHours(1)
            );

            await _cacheService.SetAsync(
                key,
                new ItemsResponseCache
                {
                    Ids = items.ConvertAll(q => q.Id),
                    Total = total,
                    Page = request.Page,
                },
                TimeSpan.FromMinutes(5)
            );

            return new GetItemsResponse
            {
                Items = items,
                Total = total,
                Page = request.Page,
            };
        }
    }

    public class ItemsResponseCache
    {
        public List<Guid> Ids { get; set; } = [];
        public int Total { get; set; }
        public int Page { get; set; }
    }
}
