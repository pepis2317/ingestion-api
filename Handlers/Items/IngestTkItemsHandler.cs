using ingestion_api.Models;
using ingestion_api.Models.Items;
using ingestion_api.Services;
using Mediator;

namespace ingestion_api.Handlers.Items
{
    public class IngestTkItemsHandler : IRequestHandler<IngestTkItemsRequest, GeneralResponse>
    {
        private readonly ItemsCsvIngester<TkDbContext> _service;

        public IngestTkItemsHandler(ItemsCsvIngester<TkDbContext> service)
        {
            _service = service;
        }

        public async ValueTask<GeneralResponse> Handle(
            IngestTkItemsRequest request,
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
