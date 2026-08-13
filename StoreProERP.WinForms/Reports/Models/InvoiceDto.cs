namespace StoreProERP.Reports.Models;

public class InvoiceDto
{
    public string CompanyName { get; set; } = "STOREPRO ERP";

    public string CompanyAddress { get; set; } = string.Empty;

    public string InvoiceNo { get; set; } = string.Empty;

    public DateTime InvoiceDate { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public decimal GrandTotal { get; set; }

    public List<InvoiceItemDto> Items { get; set; } = new();
}