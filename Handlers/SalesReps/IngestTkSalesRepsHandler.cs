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

        public IngestTkSalesRepsHandler(SalesRepsCsvIngester<TkDbContext> service)
        {
            _service = service;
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
            return new GeneralResponse { Success = true, Message = result };
        }
    }
}
