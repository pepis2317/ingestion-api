using ingestion_api.Models;
using ingestion_api.Models.Customers;
using ingestion_api.Services;
using Mediator;

namespace ingestion_api.Handlers.Customers
{
    public class GetTkCustomersHandler
        : IRequestHandler<GetTkCustomersRequest, GetCustomersResponse>
    {
        private readonly GetCustomers<TkDbContext> _service;

        public GetTkCustomersHandler(GetCustomers<TkDbContext> service)
        {
            _service = service;
        }

        public async ValueTask<GetCustomersResponse> Handle(
            GetTkCustomersRequest request,
            CancellationToken cancellationToken
        )
        {
            return await _service.Handle("tk", request, cancellationToken);
        }
    }
}
