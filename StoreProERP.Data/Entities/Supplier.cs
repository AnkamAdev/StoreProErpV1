    namespace StoreProERP.Data.Entities;

public class Supplier
{
    public int SupplierId { get; set; }

    public string SupplierCode { get; set; } = string.Empty;

    public string SupplierName { get; set; } = string.Empty;

    public string? ContactPerson { get; set; }

    public string MobileNo { get; set; } = string.Empty;

    public string? AlternateMobileNo { get; set; }

    public string? Email { get; set; }

    public string? TaxRegistrationNumber { get; set; }

    public string? IdentityNumber { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? PostalCode { get; set; }

    public decimal OpeningBalance { get; set; }

    public decimal CreditLimit { get; set; }

    public string? BankName { get; set; }

    public string? AccountNumber { get; set; }

    public string? IFSCCode { get; set; }

    public string? ImagePath { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public ICollection<Purchase> Purchases { get; set; }
    = new List<Purchase>();
}