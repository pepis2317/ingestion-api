using Mediator;

namespace ingestion_api.Models.SalesReps
{
    public class IngestTkSalesRepsRequest : IRequest<GeneralResponse>
    {
        public IFormFile File { get; set; } = default!;
    }
}
