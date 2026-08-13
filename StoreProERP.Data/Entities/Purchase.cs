using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Data.Entities;

public class Purchase
{
    public int PurchaseId { get; set; }

    public string PurchaseNo { get; set; } = string.Empty;

    public DateTime PurchaseDate { get; set; }

    public int SupplierId { get; set; }

    public string? InvoiceNo { get; set; }

    public decimal TotalAmount { get; set; }

    public string? Remarks { get; set; }

    public bool IsCancelled { get; set; }

    public DateTime CreatedDate { get; set; }

    // Navigation

    public Supplier Supplier { get; set; } = null!;

    public ICollection<PurchaseDetail> PurchaseDetails { get; set; }
        = new List<PurchaseDetail>();

    public ICollection<PurchaseReturn> PurchaseReturns
    = new List<PurchaseReturn>();
}
