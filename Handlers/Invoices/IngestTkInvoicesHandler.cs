using ingestion_api.Models;
using ingestion_api.Models.Invoices;
using ingestion_api.Services;
using Mediator;

namespace ingestion_api.Handlers.Invoices
{
    public class IngestTkInvoicesHandler : IRequestHandler<IngestTkInvoicesRequest, GeneralResponse>
    {
        private readonly InvoicesCsvIngester<TkDbContext> _service;
        private readonly ICacheService _cacheService;

        public IngestTkInvoicesHandler(
            InvoicesCsvIngester<TkDbContext> service,
            ICacheService cacheService
        )
        {
            _service = service;
            _cacheService = cacheService;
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
            await _cacheService.IncrementAsync("tk:invoice:version");
            return new GeneralResponse { Success = true, Message = result };
        }
    }
}
