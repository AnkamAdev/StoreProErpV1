public class SaleDetailDto
{
    public int SaleDetailId { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string UnitName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal SellingPrice { get; set; }

    public decimal LineTotal { get; set; }
}