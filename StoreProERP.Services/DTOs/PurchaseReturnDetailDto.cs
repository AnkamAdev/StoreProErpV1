using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Services.DTOs
{
    public class PurchaseReturnDetailDto
    {
        public int PurchaseReturnDetailId { get; set; }

        public int PurchaseReturnId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public decimal PurchasedQuantity { get; set; }

        public decimal AlreadyReturnedQuantity { get; set; }

        public decimal ReturnableQuantity { get; set; }

        public decimal ReturnQuantity { get; set; }

        public decimal PurchasePrice { get; set; }

        public decimal LineTotal { get; set; }
    }
}
