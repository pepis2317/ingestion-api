namespace ingestion_api.Models.SalesReps
{
    public class GetSalesRepsResponse
    {
        public List<SalesRep> SalesReps { get; set; } = [];
        public int Total { get; set; }
        public int Page { get; set; }
    }
}
