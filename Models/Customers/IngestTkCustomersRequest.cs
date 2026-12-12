using Mediator;

namespace ingestion_api.Models.Customers
{
    public class IngestTkCustomersRequest : IRequest<GeneralResponse>
    {
        public IFormFile File { get; set; } = default!;
    }
}
