using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using StoreProERP.Shared.Enums;

namespace StoreProERP.Services.DTOs;

public class StockMovementDto
{
    public int StockMovementId { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;

    public string UnitName { get; set; } = string.Empty;

    public DateTime MovementDate { get; set; }

    public StockMovementType MovementType { get; set; }

    public string ReferenceNo { get; set; } = string.Empty;

    public int? ReferenceId { get; set; }

    public decimal QuantityIn { get; set; }

    public decimal QuantityOut { get; set; }

    public decimal Balance { get; set; }

    public string? Remarks { get; set; }

    public DateTime CreatedDate { get; set; }
}
