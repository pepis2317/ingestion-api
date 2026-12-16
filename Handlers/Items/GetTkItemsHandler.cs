using ingestion_api.Models.Items;
using ingestion_api.Services;
using Mediator;

namespace ingestion_api.Handlers.Items
{
    public class GetTkItemsHandler : IRequestHandler<GetTkItemsRequest, GetItemsResponse>
    {
        private readonly GetItems _service;

        public GetTkItemsHandler(GetItems service)
        {
            _service = service;
        }

        public async ValueTask<GetItemsResponse> Handle(
            GetTkItemsRequest request,
            CancellationToken cancellationToken
        )
        {
            return await _service.Handle("tk", request, cancellationToken);
        }
    }
}
