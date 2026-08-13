using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Data.Entities
{
    public class SalesReturn
    {
        public int SalesReturnId { get; set; }

        public string ReturnNo { get; set; } = string.Empty;

        public DateTime ReturnDate { get; set; }

        public int SaleId { get; set; }

        public Sale Sale { get; set; } = null!;

        public int CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;

        public decimal TotalAmount { get; set; }

        public string? Remarks { get; set; }

        public ICollection<SalesReturnDetail> Details
            = new List<SalesReturnDetail>();
    }
}
