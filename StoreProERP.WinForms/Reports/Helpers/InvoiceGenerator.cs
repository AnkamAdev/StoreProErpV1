using System.Text;
using StoreProERP.Services.DTOs;

namespace StoreProERP.Reports.Helpers;

public static class InvoiceGenerator
{
    public static string GenerateHtml(
        string template,
        InvoiceDto invoice)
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
        ₹ {item.Rate:N2}
    </td>

    <td class='amount'>
        ₹ {item.Amount:N2}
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
                "{{Items}}",
                rows.ToString());
    }
}