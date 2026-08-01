namespace StoreProERP.Services.DTOs;

public class PurchaseDto
{
    public int PurchaseId { get; set; }

    public string PurchaseNo { get; set; } = string.Empty;

    public DateTime PurchaseDate { get; set; }

    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = string.Empty;

    public string? InvoiceNo { get; set; }

    public decimal TotalAmount { get; set; }

    public string? Remarks { get; set; }

    public bool IsCancelled { get; set; }

    public List<PurchaseDetailDto> Details { get; set; }
        = new();
}