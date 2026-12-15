namespace ingestion_api.Models.Items
{
    public class GetItemsResponse
    {
        public List<Item> Items { get; set; } = [];
        public int Total { get; set; }
        public int Page { get; set; }
    }
}
