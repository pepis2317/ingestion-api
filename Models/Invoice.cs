namespace ingestion_api.Models
{
    public class Invoice
    {
        public string Id { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string? SalesRepId1 { get; set; }
        public SalesRep? SalesRep1 { get; set; }
        public string? SalesRepId2 { get; set; }
        public SalesRep? SalesRep2 { get; set; }
        public string? SalesRepId3 { get; set; }
        public SalesRep? SalesRep3 { get; set; }
        public string? SalesRepId4 { get; set; }
        public SalesRep? SalesRep4 { get; set; }
        public string? CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public ICollection<InvoiceItem> InvoiceItems { get; set; } = [];
    }
}
