using ingestion_api.Models;
using ingestion_api.Models.SalesReps;
using ingestion_api.Services;
using Mediator;

namespace ingestion_api.Handlers.SalesReps
{
    public class IngestTkSalesRepsHandler
        : IRequestHandler<IngestTkSalesRepsRequest, GeneralResponse>
    {
        private readonly SalesRepsCsvIngester<TkDbContext> _service;
        private readonly ICacheService _cacheService;

        public IngestTkSalesRepsHandler(
            SalesRepsCsvIngester<TkDbContext> service,
            ICacheService cacheService
        )
        {
            _service = service;
            _cacheService = cacheService;
        }

        public async ValueTask<GeneralResponse> Handle(
            IngestTkSalesRepsRequest request,
            CancellationToken cancellationToken
        )
        {
            var result = await _service.IngestAsync(
                request.File.OpenReadStream(),
                cancellationToken
            );
            await _cacheService.IncrementAsync("tk:sales-rep:version");
            return new GeneralResponse { Success = true, Message = result };
        }
    }
}
