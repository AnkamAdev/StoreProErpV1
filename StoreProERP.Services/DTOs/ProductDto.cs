namespace StoreProERP.Services.DTOs;

public class ProductDto
{
    public int ProductId { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public int BrandId { get; set; }

    public int UnitId { get; set; }

    public string? Barcode { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal SellingPrice { get; set; }

    public decimal OpeningStock { get; set; }

    public decimal CurrentStock { get; set; }

    public decimal ReorderLevel { get; set; }

    public string? Description { get; set; }

    public string? ImagePath { get; set; }

    public bool IsActive { get; set; }

    // Display fields
    public string CategoryName { get; set; } = string.Empty;

    public string BrandName { get; set; } = string.Empty;

    public string UnitName { get; set; } = string.Empty;
}