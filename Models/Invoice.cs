namespace ingestion_api.Models
{
    public class Invoice
    {
        public string Id { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public string SalesRepId { get; set; } = string.Empty;
        public string CustomerId { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public ICollection<InvoiceItem> InvoiceItems { get; set; } = [];
    }
}
