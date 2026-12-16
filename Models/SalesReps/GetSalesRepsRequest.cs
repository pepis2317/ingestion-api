using ingestion_api.Services;
using Mediator;

namespace ingestion_api.Models.SalesReps
{
    public class GetSalesRepsRequest : IRequest<GetSalesRepsResponse>
    {
        public string? Query { get; set; }
        public string? OrderBy { get; set; }
        public bool Descending { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
