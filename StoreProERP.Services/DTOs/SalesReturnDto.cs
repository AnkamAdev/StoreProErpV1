using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Services.DTOs;

public class SalesReturnDto
{
    public int SalesReturnId { get; set; }

    public string ReturnNo { get; set; } = string.Empty;

    public DateTime ReturnDate { get; set; }

    public int SaleId { get; set; }

    public string SaleNo { get; set; } = string.Empty;

    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public string? Remarks { get; set; }

    public List<SalesReturnDetailDto> Details { get; set; }
        = new();
}