using Mediator;

namespace ingestion_api.Models.Invoices
{
    public class IngestTkInvoicesRequest : IRequest<GeneralResponse>
    {
        public IFormFile File { get; set; } = default!;
    }
}
