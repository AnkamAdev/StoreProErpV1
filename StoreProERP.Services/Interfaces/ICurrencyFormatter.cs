using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreProERP.Services.Interfaces;

public interface ICurrencyFormatter
{
    string Format(decimal amount);

    string FormatNumber(decimal amount);

    string CurrencyCode { get; }

    string CurrencySymbol { get; }
}
