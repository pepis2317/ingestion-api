namespace ingestion_api.Models.Invoices
{
    public class GetInvoicesResponse
    {
        public List<Invoice> Invoices { get; set; } = [];
        public int Total { get; set; }
        public int Page { get; set; }
    }
}
