namespace ingestion_api.Models.Customers
{
    public class GetCustomersResponse
    {
        public List<Customer> Customers { get; set; } = [];
        public int Total { get; set; }
        public int Page { get; set; }
    }
}
