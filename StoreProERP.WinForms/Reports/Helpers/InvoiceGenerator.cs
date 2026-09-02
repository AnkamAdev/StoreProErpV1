using StoreProERP.Services.DTOs;
using StoreProERP.Services.Interfaces;
using System.Text;

namespace StoreProERP.Reports.Helpers;

public   class InvoiceGenerator
{
    private readonly ICurrencyFormatter _currencyFormatter;

    public InvoiceGenerator(
      ICurrencyFormatter currencyFormatter)
    {
        _currencyFormatter = currencyFormatter;
    }
    public   string GenerateHtml(
        string template,
        InvoiceDto invoice, 
        ICurrencyFormatter currencyFormatter)
    {
        StringBuilder rows = new();

        foreach (var item in invoice.Items)
        {
            rows.Append($@"
<tr>

    <td class='code'>
        {item.ProductCode}
    </td>

    <td class='product'>
        {item.ProductName}
    </td>

    <td class='unit'>
        {item.UnitName}
    </td>

    <td class='qty'>
        {item.Quantity:0.###}
    </td>

    <td class='rate'>
         {currencyFormatter.CurrencySymbol} {item.Rate:N2}
    </td>

    <td class='amount'>
        {currencyFormatter.CurrencySymbol} {item.Amount:N2}
    </td>

</tr>");
        }

        return template
            .Replace(
                "{{CompanyName}}",
                invoice.CompanyName)

            .Replace(
                "{{CompanyAddress}}",
                invoice.CompanyAddress)

            .Replace(
                "{{InvoiceNo}}",
                invoice.InvoiceNo)

            .Replace(
                "{{InvoiceDate}}",
                invoice.InvoiceDate.ToString("dd-MMM-yyyy"))

            .Replace(
                "{{CustomerName}}",
                invoice.CustomerName)

             .Replace(
                "{{GrandTotal}}",
                invoice.GrandTotal.ToString("N2"))

             .Replace(
                "{{CurrencySymbol}}",
                currencyFormatter.CurrencySymbol)

            .Replace(
                "{{Items}}",
                rows.ToString());
    }
}