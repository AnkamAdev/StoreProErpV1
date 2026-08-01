namespace StoreProERP.Services.DTOs;

public class PurchaseDetailDto
{
    public int PurchaseDetailId { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string UnitName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal LineTotal { get; set; }
}
