using Mediator;

namespace ingestion_api.Models.Items
{
    public class GetItemsRequest : IRequest<GetItemsResponse>
    {
        public string? Query { get; set; }
        public string? OrderBy { get; set; }
        public string? Type { get; set; }
        public string? Brand { get; set; }
        public bool Descending { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
