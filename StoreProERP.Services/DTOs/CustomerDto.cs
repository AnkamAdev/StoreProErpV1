using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Services.DTOs;

public class CustomerDto
{
    public int CustomerId { get; set; }

    public string CustomerCode { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string? ContactPerson { get; set; }

    public string MobileNo { get; set; } = string.Empty;

    public string? AlternateMobileNo { get; set; }

    public string? Email { get; set; }

    public string? TaxRegistrationNumber { get; set; }

    public string AddressLine1 { get; set; } = string.Empty;

    public string? AddressLine2 { get; set; }

    public string City { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;

    public string? PostalCode { get; set; }

    public decimal CreditLimit { get; set; }

    public decimal OpeningBalance { get; set; }

    public string? ImagePath { get; set; }

    public bool IsActive { get; set; }
}