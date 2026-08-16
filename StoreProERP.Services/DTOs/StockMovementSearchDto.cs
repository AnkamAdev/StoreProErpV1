using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using StoreProERP.Shared.Enums;

namespace StoreProERP.Services.DTOs;

public class StockMovementSearchDto
{
    public int? ProductId { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public StockMovementType? MovementType { get; set; }

    public string? ReferenceNo { get; set; }
}