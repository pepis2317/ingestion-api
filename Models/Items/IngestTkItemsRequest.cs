using Mediator;

namespace ingestion_api.Models.Items
{
    public class IngestTkItemsRequest : IRequest<GeneralResponse>
    {
        public IFormFile File { get; set; } = default!;
    }
}
