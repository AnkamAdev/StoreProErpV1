namespace StoreProERP.Shared.Validation;

public static class ValidationHelper
{
    public static bool IsNullOrWhiteSpace(string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    public static bool HasValue(string? value)
    {
        return !string.IsNullOrWhiteSpace(value);
    }

}