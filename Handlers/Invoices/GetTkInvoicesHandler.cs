using ingestion_api.Handlers.Customers;
using ingestion_api.Models;
using ingestion_api.Models.Invoices;
using ingestion_api.Services;
using Mediator;

namespace ingestion_api.Handlers.Invoices
{
    public class GetTkInvoicesHandler : IRequestHandler<GetTkInvoicesRequest, GetInvoicesResponse>
    {
        private readonly GetInvoices<TkDbContext> _service;

        public GetTkInvoicesHandler(GetInvoices<TkDbContext> service)
        {
            _service = service;
        }

        public async ValueTask<GetInvoicesResponse> Handle(
            GetTkInvoicesRequest request,
            CancellationToken cancellationToken
        )
        {
            return await _service.Handle("tk", request, cancellationToken);
        }
    }
}
