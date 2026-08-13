using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Data.Entities
{
    public class PurchaseReturnDetail
    {
        public int PurchaseReturnDetailId { get; set; }

        public int PurchaseReturnId { get; set; }

        public PurchaseReturn PurchaseReturn { get; set; } = null!;

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;

        public decimal Quantity { get; set; }

        public decimal PurchasePrice { get; set; }

        public decimal LineTotal { get; set; }
    }
}
