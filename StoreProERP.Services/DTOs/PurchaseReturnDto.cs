using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Services.DTOs
{
    public class PurchaseReturnDto
    {
        public int PurchaseReturnId { get; set; }

        public string ReturnNo { get; set; } = string.Empty;

        public DateTime ReturnDate { get; set; }

        public int PurchaseId { get; set; }

        public string PurchaseNo { get; set; } = string.Empty;

        public int SupplierId { get; set; }

        public string SupplierName { get; set; } = string.Empty;

        public decimal TotalAmount { get; set; }

        public string? Remarks { get; set; }

        public List<PurchaseReturnDetailDto> Details { get; set; }
            = new();
    }

}
