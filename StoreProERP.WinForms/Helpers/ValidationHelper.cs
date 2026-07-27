using System.Net.Mail;

namespace StoreProERP.Helpers;

public static class ValidationHelper
{
    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return true;

        try
        {
            var address = new MailAddress(email);
            return address.Address == email;
        }
        catch
        {
            return false;
        }
    }

    public static bool IsValidMobile(string? mobile)
    {
        if (string.IsNullOrWhiteSpace(mobile))
            return false;

        return mobile.Length == 10 &&
               mobile.All(char.IsDigit);
    }

    public static bool IsValidPostalCode(string? postalCode)
    {
        if (string.IsNullOrWhiteSpace(postalCode))
            return true;

        return postalCode.All(char.IsDigit);
    }

    public static bool IsValidGSTIN(string? gstin)
    {
        if (string.IsNullOrWhiteSpace(gstin))
            return true;

        return gstin.Length == 15;
    }

    public static bool HasMinimumLength(string? value, int length)
    {
        return !string.IsNullOrWhiteSpace(value)
               && value.Trim().Length >= length;
    }
}