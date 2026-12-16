using ingestion_api.Models;
using ingestion_api.Models.Items;
using ingestion_api.Services;
using Mediator;

namespace ingestion_api.Handlers.Items
{
    public class GetTkItemsHandler : IRequestHandler<GetTkItemsRequest, GetItemsResponse>
    {
        private readonly GetItems<TkDbContext> _service;

        public GetTkItemsHandler(GetItems<TkDbContext> service)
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
