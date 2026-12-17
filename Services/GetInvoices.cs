using System.Linq.Expressions;
using ingestion_api.Models;
using ingestion_api.Models.Invoices;
using ingestion_api.Models.Items;
using Microsoft.EntityFrameworkCore;

namespace ingestion_api.Services
{
    public class GetInvoices<TContext>
        where TContext : BaseDbContext
    {
        private readonly TContext _db;
        private readonly ICacheService _cacheService;

        public GetInvoices(TContext db, ICacheService cacheService)
        {
            _db = db;
            _cacheService = cacheService;
        }

        public async Task<GetInvoicesResponse> Handle(
            string prefix,
            GetInvoicesRequest request,
            CancellationToken ct
        )
        {
            var version = await _cacheService.GetAsync<long>($"{prefix}:invoice:version");
            var key = $"{prefix}:v{version}:" + CacheKeys.GetInvoices(request);
            var cachedResponse = await _cacheService.GetAsync<GetInvoicesResponse>(key);
            if (cachedResponse != null)
            {
                return cachedResponse;
            }
            var query = _db.Invoices.AsNoTracking().AsQueryable();
            if (!string.IsNullOrEmpty(request.Query))
            {
                var search = request.Query.Trim().ToLowerInvariant();

                query = query.Where(q => q.Id.ToLower().Contains(search));
            }
            if (request.DateFrom is DateOnly dateFrom && request.DateTo is DateOnly dateTo)
            {
                var from = dateFrom.ToDateTime(TimeOnly.MinValue);
                var toExclusive = dateTo.AddDays(1).ToDateTime(TimeOnly.MinValue);

                query = query.Where(q => q.Date >= from && q.Date < toExclusive);
            }
            if (!string.IsNullOrEmpty(request.CustomerId))
            {
                query = query.Where(q => q.CustomerId == request.CustomerId);
            }
            if (!string.IsNullOrEmpty(request.SalesRepId))
            {
                query = query.Where(q =>
                    q.SalesRepId1 == request.SalesRepId
                    || q.SalesRepId2 == request.SalesRepId
                    || q.SalesRepId3 == request.SalesRepId
                    || q.SalesRepId4 == request.SalesRepId
                );
            }
            var orderBy = (request.OrderBy ?? "").ToLowerInvariant();
            var desc = request.Descending;

            IOrderedQueryable<Invoice> ordered = orderBy switch
            {
                "customerid" => desc
                    ? query.OrderByDescending(q => q.CustomerId)
                    : query.OrderBy(q => q.CustomerId),

                "salesrepid1" => desc
                    ? query.OrderByDescending(q => q.SalesRepId1)
                    : query.OrderBy(q => q.SalesRepId1),

                "salesrepid2" => desc
                    ? query.OrderByDescending(q => q.SalesRepId2)
                    : query.OrderBy(q => q.SalesRepId2),

                "salesrepid3" => desc
                    ? query.OrderByDescending(q => q.SalesRepId3)
                    : query.OrderBy(q => q.SalesRepId4),

                "date" => desc ? query.OrderByDescending(q => q.Date) : query.OrderBy(q => q.Date),

                _ => desc ? query.OrderByDescending(q => q.Id) : query.OrderBy(q => q.Id),
            };

            query = ordered.ThenBy(q => q.Id);

            var total = await query.CountAsync(ct);
            var invoices = await query
                .Include(q => q.InvoiceItems)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var response = new GetInvoicesResponse
            {
                Invoices = invoices,
                Total = total,
                Page = request.Page,
            };

            await _cacheService.SetAsync(key, response, TimeSpan.FromMinutes(5));

            return response;
        }
    }
}
