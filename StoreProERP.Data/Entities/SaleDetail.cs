using StoreProERP.Data.Entities;

public class SaleDetail
{
    public int SaleDetailId { get; set; }

    public int SaleId { get; set; }

    public Sale Sale { get; set; } = null!;

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal SellingPrice { get; set; }

    public decimal LineTotal { get; set; }
}
