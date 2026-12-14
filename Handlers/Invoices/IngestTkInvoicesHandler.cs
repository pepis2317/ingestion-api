using ingestion_api.Models;
using ingestion_api.Models.Invoices;
using ingestion_api.Services;
using Mediator;

namespace ingestion_api.Handlers.Invoices
{
    public class IngestTkInvoicesHandler : IRequestHandler<IngestTkInvoicesRequest, GeneralResponse>
    {
        private readonly InvoicesCsvIngester<TkDbContext> _service;

        public IngestTkInvoicesHandler(InvoicesCsvIngester<TkDbContext> service)
        {
            _service = service;
        }

        public async ValueTask<GeneralResponse> Handle(
            IngestTkInvoicesRequest request,
            CancellationToken cancellationToken
        )
        {
            var result = await _service.IngestAsync(
                request.File.OpenReadStream(),
                cancellationToken
            );
            return new GeneralResponse { Success = true, Message = result };
        }
    }
}
