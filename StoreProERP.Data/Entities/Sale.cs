using StoreProERP.Data.Entities;

public class Sale
{
    public int SaleId { get; set; }

    public string SaleNo { get; set; } = string.Empty;

    public DateTime SaleDate { get; set; }

    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public string? InvoiceNo { get; set; }

    public decimal TotalAmount { get; set; }

    public string? Remarks { get; set; }

    public bool IsCancelled { get; set; }

    public ICollection<SaleDetail> Details
        = new List<SaleDetail>();

    public ICollection<SalesReturn> SalesReturns
       = new List<SalesReturn>();
}
