using ingestion_api.Models;
using ingestion_api.Models.SalesReps;
using ingestion_api.Services;
using Mediator;

namespace ingestion_api.Handlers.SalesReps
{
    public class GetTkSalesRepsHandler
        : IRequestHandler<GetTkSalesRepsRequest, GetSalesRepsResponse>
    {
        private readonly GetSalesReps<TkDbContext> _service;

        public GetTkSalesRepsHandler(GetSalesReps<TkDbContext> service)
        {
            _service = service;
        }

        public async ValueTask<GetSalesRepsResponse> Handle(
            GetTkSalesRepsRequest request,
            CancellationToken cancellationToken
        )
        {
            return await _service.Handle("tk", request, cancellationToken);
        }
    }
}
