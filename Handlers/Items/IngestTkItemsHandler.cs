using ingestion_api.Models;
using ingestion_api.Models.Items;
using ingestion_api.Services;
using Mediator;

namespace ingestion_api.Handlers.Items
{
    public class IngestTkItemsHandler : IRequestHandler<IngestTkItemsRequest, GeneralResponse>
    {
        private readonly ItemsCsvIngester<TkDbContext> _service;
        private readonly ICacheService _cacheService;

        public IngestTkItemsHandler(
            ItemsCsvIngester<TkDbContext> service,
            ICacheService cacheService
        )
        {
            _service = service;
            _cacheService = cacheService;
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
            await _cacheService.IncrementAsync("tk:item:version");
            return new GeneralResponse { Success = true, Message = result };
        }
    }
}
