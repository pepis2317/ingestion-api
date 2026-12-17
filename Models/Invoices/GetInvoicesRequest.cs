using Mediator;

namespace ingestion_api.Models.Invoices
{
    public class GetInvoicesRequest : IRequest<GetInvoicesResponse>
    {
        public string? Query { get; set; }
        public string? OrderBy { get; set; }
        public DateOnly? DateFrom { get; set; }
        public DateOnly? DateTo { get; set; }
        public string? SalesRepId { get; set; }

        public string? CustomerId { get; set; }

        public bool Descending { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
