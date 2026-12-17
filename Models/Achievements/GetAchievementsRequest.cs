using Mediator;

namespace ingestion_api.Models.Achievements
{
    public class GetAchievementsRequest : IRequest<GetAchievementsResponse>
    {
        public string? Query { get; set; }
        public string? SalesRepId { get; set; }
        public DateOnly DateFrom { get; set; }
        public DateOnly DateTo { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
