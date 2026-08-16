using StoreProERP.Data;
using StoreProERP.Data.Context;
using StoreProERP.Data.Entities;
using StoreProERP.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Services.Common;

public static class StockMovementRecorder
{
    public static void Record(
        ApplicationDbContext context,
        Product product,
        StockMovementType movementType,
        string referenceNo,
        int? referenceId,
        decimal quantityIn,
        decimal quantityOut,
        string? remarks = null)
    {
        var movement = new StockMovement
        {
            ProductId = product.ProductId,

            MovementDate = DateTime.Now,

            MovementType = movementType,

            ReferenceNo = referenceNo,

            ReferenceId = referenceId,

            QuantityIn = quantityIn,

            QuantityOut = quantityOut,

            Balance = product.CurrentStock,

            Remarks = remarks
        };

        context.StockMovements.Add(movement);
    }
}