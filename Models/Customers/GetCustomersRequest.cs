using Mediator;

namespace ingestion_api.Models.Customers
{
    public class GetCustomersRequest : IRequest<GetCustomersResponse>
    {
        public string? Query { get; set; }
        public string? OrderBy { get; set; }
        public bool Descending { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
