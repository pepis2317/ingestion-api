namespace ingestion_api.Models;

public class InvoiceItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Quantity { get; set; }
    public decimal PriceSnapshot { get; set; }
    public decimal Discount { get; set; }
    public Guid ItemId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
