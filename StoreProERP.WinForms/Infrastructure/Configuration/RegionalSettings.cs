using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Infrastructure.Configuration;

public class RegionalSettings
{
    public const string SectionName = "RegionalSettings";

    public string CurrencyCode { get; set; } = "INR";

    public string CurrencySymbol { get; set; } = "₹";

    public string Culture { get; set; } = "en-IN";

    public int DecimalPlaces { get; set; } = 2;
}
