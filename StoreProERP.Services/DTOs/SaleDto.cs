public class SaleDto
{
    public int SaleId { get; set; }

    public string SaleNo { get; set; } = string.Empty;

    public DateTime SaleDate { get; set; }

    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string? InvoiceNo { get; set; }

    public decimal TotalAmount { get; set; }

    public string? Remarks { get; set; }

    public bool IsCancelled { get; set; }

    public List<SaleDetailDto> Details { get; set; }
        = new();
}