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
        private readonly ICacheService _cacheService;

        public IngestTkCustomersHandler(
            CustomersCsvIngester<TkDbContext> service,
            ICacheService cacheService
        )
        {
            _service = service;
            _cacheService = cacheService;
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
            await _cacheService.IncrementAsync("tk:customer:version");
            return new GeneralResponse { Success = true, Message = result };
        }
    }
}
