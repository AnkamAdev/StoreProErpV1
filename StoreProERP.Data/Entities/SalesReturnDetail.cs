using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Data.Entities
{
    public class SalesReturnDetail
    {
        public int SalesReturnDetailId { get; set; }

        public int SalesReturnId { get; set; }

        public SalesReturn SalesReturn { get; set; } = null!;

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;

        public decimal Quantity { get; set; }

        public decimal SellingPrice { get; set; }

        public decimal LineTotal { get; set; }
    }
}
