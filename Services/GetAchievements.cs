using ingestion_api.Models;
using ingestion_api.Models.Achievements;
using Microsoft.EntityFrameworkCore;

namespace ingestion_api.Services
{
    public class GetAchievements<TContext>
        where TContext : BaseDbContext
    {
        private readonly TContext _db;

        // private readonly ICacheService _cacheService;
        public GetAchievements(TContext db)
        {
            _db = db;
        }

        private decimal CalculateAmount(InvoiceItem ii)
        {
            var firstDiscount = ii.PriceSnapshot * (1 - (ii.Discount1 / 100));
            var secondDiscount = firstDiscount * (1 - (ii.Discount2 / 100));
            var thirdDiscount = secondDiscount * (1 - (ii.Discount3 / 100));
            return thirdDiscount * (1 - (ii.Discount4 / 100));
        }

        public async Task<GetAchievementsResponse> Handle(
            string prefix,
            GetAchievementsRequest request,
            CancellationToken ct
        )
        {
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
            if (!string.IsNullOrEmpty(request.Query))
            {
                var search = request.Query.Trim().ToLowerInvariant();
                query = query.Where(q =>
                    q.Customer!.Name.ToLower().Contains(search)
                    || q.CustomerId!.ToLower().Contains(search)
                );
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
            var achievements = await query
                .SelectMany(
                    invoice => invoice.InvoiceItems,
                    (invoice, invoiceItem) =>
                        new InvoiceItemDto
                        {
                            CustomerId = invoice.CustomerId,
                            SalesRepId1 = invoice.SalesRepId1,
                            SalesRepId2 = invoice.SalesRepId2,
                            SalesRepId3 = invoice.SalesRepId3,
                            SalesRepId4 = invoice.SalesRepId4,
                            Year = invoice.Date.Year,
                            Month = invoice.Date.Month,
                            Quantity = invoiceItem.Quantity,
                            Amount =
                                invoiceItem.Quantity
                                * invoiceItem.PriceSnapshot
                                * (1 - (invoiceItem.Discount1 / 100m))
                                * (1 - (invoiceItem.Discount2 / 100m))
                                * (1 - (invoiceItem.Discount3 / 100m))
                                * (1 - (invoiceItem.Discount4 / 100m)),
                        }
                )
                .GroupBy(x => new
                {
                    x.CustomerId,
                    x.SalesRepId1,
                    x.SalesRepId2,
                    x.SalesRepId3,
                    x.SalesRepId4,
                    x.Year,
                    x.Month,
                })
                .Select(g => new
                {
                    g.Key.CustomerId,
                    g.Key.SalesRepId1,
                    g.Key.SalesRepId2,
                    g.Key.SalesRepId3,
                    g.Key.SalesRepId4,
                    g.Key.Year,
                    g.Key.Month,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalAmount = g.Sum(x => x.Amount),
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ThenBy(x => x.CustomerId)
                .ThenBy(x => x.SalesRepId1)
                .ThenBy(x => x.SalesRepId2)
                .ThenBy(x => x.SalesRepId3)
                .ThenBy(x => x.SalesRepId4)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            return new GetAchievementsResponse { };
        }
    }

    public class InvoiceItemDto
    {
        public string? CustomerId { get; set; }
        public string? SalesRepId1 { get; set; }
        public string? SalesRepId2 { get; set; }
        public string? SalesRepId3 { get; set; }
        public string? SalesRepId4 { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Quantity { get; set; }
        public decimal Amount { get; set; }
    }
}
