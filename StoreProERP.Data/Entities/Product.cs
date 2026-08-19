using System.ComponentModel.DataAnnotations;

namespace StoreProERP.Data.Entities;

public class Product
{
    public int ProductId { get; set; }

    [Required]
    [MaxLength(30)]
    public string ProductCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string ProductName { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    [MaxLength(50)]
    public string? Barcode { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal SellingPrice { get; set; }

    public decimal ReorderLevel { get; set; }

    public decimal CurrentStock { get; set; }

    public string? UpgradeTestNote { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; }

    public DateTime? ModifiedDate { get; set; } 

    [MaxLength(500)]
    public string? ImagePath { get; set; }

    public int BrandId { get; set; }

    public int UnitId { get; set; }

    public decimal OpeningStock { get; set; }

    public string? Description { get; set; }

    public Category Category { get; set; } = null!;

    public Brand Brand { get; set; } = null!;

    public Unit Unit { get; set; } = null!;

    public ICollection<StockMovement> StockMovements { get; set; }
    = new List<StockMovement>();

    public string UpgradeTestCategory { get; set; } = string.Empty;

}