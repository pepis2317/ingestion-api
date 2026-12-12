using ingestion_api.Models;
using ingestion_api.Models.Customers;
using ingestion_api.Services;
using Mediator;

namespace ingestion_api.Handlers.Customers
{
    public class IngestTkCustomersHandler
        : IRequestHandler<IngestTkCustomersRequest, GeneralResponse>
    {
        private readonly CustomersCsvIngester<TkDbContext> _service;

        public IngestTkCustomersHandler(CustomersCsvIngester<TkDbContext> service)
        {
            _service = service;
        }

        public async ValueTask<GeneralResponse> Handle(
            IngestTkCustomersRequest request,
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
