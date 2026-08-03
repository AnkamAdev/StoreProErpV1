public class SaleSearchDto
{
    public string? SaleNo { get; set; }

    public int? CustomerId { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public bool IncludeCancelled { get; set; }
}