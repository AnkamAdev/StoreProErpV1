namespace StoreProERP.Services.DTOs.Products;

public class ProductDto
{
    public int ProductId { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    // Display only
    public string CategoryName { get; set; } = string.Empty;

    public string? Barcode { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal SellingPrice { get; set; }

    public int ReorderLevel { get; set; }

    public decimal CurrentStock { get; set; }

    public bool IsActive { get; set; }

    public string? ImagePath { get; set; }
}