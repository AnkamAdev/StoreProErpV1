using System.Globalization;
using System.Windows.Forms;

namespace StoreProERP.Helpers;

public static class InputValidationHelper
{
    /// <summary>
    /// Allows only decimal numbers.
    /// </summary>
    public static void AllowDecimalOnly(object? sender, KeyPressEventArgs e)
    {
        if (sender is not TextBox textBox)
            return;

        if (char.IsControl(e.KeyChar))
            return;

        if (char.IsDigit(e.KeyChar))
            return;

        char separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0];

        if (e.KeyChar == separator && !textBox.Text.Contains(separator))
            return;

        e.Handled = true;
    }

    /// <summary>
    /// Allows only whole numbers.
    /// </summary>
    public static void AllowIntegerOnly(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) &&
            !char.IsDigit(e.KeyChar))
        {
            e.Handled = true;
        }
    }

    /// <summary>
    /// Returns decimal value.
    /// </summary>
    public static decimal GetDecimalValue(TextBox textBox)
    {
        if (decimal.TryParse(
            textBox.Text,
            out decimal value))
        {
            return value;
        }

        return 0;
    }

    /// <summary>
    /// Returns integer value.
    /// </summary>
    public static int GetIntValue(TextBox textBox)
    {
        if (int.TryParse(
            textBox.Text,
            out int value))
        {
            return value;
        }

        return 0;
    }

    /// <summary>
    /// Validates decimal textbox.
    /// </summary>
    public static bool ValidateDecimal(
        TextBox textBox,
        string fieldName)
    {
        if (!decimal.TryParse(textBox.Text, out _))
        {
            MessageBox.Show(
                $"{fieldName} is invalid.",
                "Validation",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            textBox.Focus();

            return false;
        }

        return true;
    }

    /// <summary>
    /// Formats decimal textbox.
    /// </summary>
    public static void FormatDecimal(
        TextBox textBox,
        int decimalPlaces = 2)
    {
        if (decimal.TryParse(textBox.Text, out decimal value))
        {
            textBox.Text = value.ToString($"N{decimalPlaces}");
        }
    }

    /// <summary>
    /// Returns zero when empty.
    /// </summary>
    public static decimal GetDecimalOrZero(TextBox textBox)
    {
        return GetDecimalValue(textBox);
    }
}
