using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Shared.Enums;

public enum StockMovementType
{
    OpeningStock = 1,

    Purchase = 2,

    PurchaseCancellation = 3,

    Sale = 4,

    SalesCancellation = 5,

    PurchaseReturn = 6,

    SalesReturn = 7
}
