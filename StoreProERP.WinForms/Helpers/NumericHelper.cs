using System.Globalization;

namespace StoreProERP.Helpers;

public static class NumericHelper
{
    public static decimal ToDecimal(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0m;

        decimal.TryParse(
            value,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            out decimal result);

        return result;
    }

    public static int ToInt(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0;

        int.TryParse(value, out int result);

        return result;
    }

    public static double ToDouble(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0;

        double.TryParse(
            value,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            out double result);

        return result;
    }

    public static string FormatMoney(decimal value)
    {
        return value.ToString("N2");
    }

    public static string FormatQuantity(decimal value)
    {
        return value.ToString("N3");
    }
}