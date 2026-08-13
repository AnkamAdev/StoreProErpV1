using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Data.Entities
{
    public class PurchaseReturn
    {
        public int PurchaseReturnId { get; set; }

        public string ReturnNo { get; set; } = string.Empty;

        public DateTime ReturnDate { get; set; }

        public int PurchaseId { get; set; }

        public Purchase Purchase { get; set; } = null!;

        public int SupplierId { get; set; }

        public Supplier Supplier { get; set; } = null!;

        public decimal TotalAmount { get; set; }

        public string? Remarks { get; set; }

        public ICollection<PurchaseReturnDetail> Details { get; set; }
            = new List<PurchaseReturnDetail>();
    }
}
