using System.Globalization;

namespace StoreProERP.Helpers;

public static class NumericHelper
{
    private const NumberStyles NumericStyles =
        NumberStyles.AllowLeadingSign |
        NumberStyles.AllowDecimalPoint |
        NumberStyles.AllowLeadingWhite |
        NumberStyles.AllowTrailingWhite;

    public static decimal ToDecimal(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0m;

        if (decimal.TryParse(
                value,
                NumericStyles,
                CultureInfo.InvariantCulture,
                out decimal result))
        {
            return result;
        }

        return 0m;
    }

    public static int ToInt(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0;

        if (int.TryParse(
                value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out int result))
        {
            return result;
        }

        return 0;
    }

    public static double ToDouble(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0d;

        if (double.TryParse(
                value,
                NumericStyles,
                CultureInfo.InvariantCulture,
                out double result))
        {
            return result;
        }

        return 0d;
    }

    public static string FormatMoney(decimal value)
    {
        return value.ToString(
            "0.00",
            CultureInfo.InvariantCulture);
    }

    public static string FormatQuantity(decimal value)
    {
        return value.ToString(
            "0.000",
            CultureInfo.InvariantCulture);
    }
}