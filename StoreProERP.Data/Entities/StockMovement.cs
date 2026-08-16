using StoreProERP.Data.Entities;
using StoreProERP.Shared.Enums;
public class StockMovement
{
    public int StockMovementId { get; set; }

    public int ProductId { get; set; }

    public DateTime MovementDate { get; set; }

    public StockMovementType MovementType { get; set; }

    public string ReferenceNo { get; set; } = string.Empty;

    public int? ReferenceId { get; set; }

    public decimal QuantityIn { get; set; }

    public decimal QuantityOut { get; set; }

    public decimal Balance { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedDate { get; set; }

    public Product Product { get; set; } = null!;
}