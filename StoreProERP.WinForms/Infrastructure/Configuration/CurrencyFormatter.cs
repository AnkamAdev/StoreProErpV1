using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using Microsoft.Extensions.Options;
using StoreProERP.Services.Interfaces;

namespace StoreProERP.Infrastructure.Configuration;

public class CurrencyFormatter : ICurrencyFormatter
{
    private readonly RegionalSettings _settings;
    private readonly NumberFormatInfo _numberFormat;

    public CurrencyFormatter(
        IOptions<RegionalSettings> options)
    {
        _settings = options.Value;

        ValidateSettings();

        var culture =
            CultureInfo.GetCultureInfo(
                _settings.Culture);

        _numberFormat =
            (NumberFormatInfo)culture.NumberFormat.Clone();

        _numberFormat.CurrencySymbol =
            _settings.CurrencySymbol;

        _numberFormat.CurrencyDecimalDigits =
            _settings.DecimalPlaces;

        _numberFormat.NumberDecimalDigits =
            _settings.DecimalPlaces;
    }

    public string CurrencyCode =>
        _settings.CurrencyCode;

    public string CurrencySymbol =>
        _settings.CurrencySymbol;

    public string FormatWithoutSymbol(decimal amount)
    {
        return amount.ToString(
            $"N{_settings.DecimalPlaces}",
            _numberFormat);
    }

    private void ValidateSettings()
    {
        if (string.IsNullOrWhiteSpace(
                _settings.CurrencyCode))
        {
            throw new InvalidOperationException(
                "RegionalSettings:CurrencyCode is not configured.");
        }

        if (string.IsNullOrWhiteSpace(
                _settings.CurrencySymbol))
        {
            throw new InvalidOperationException(
                "RegionalSettings:CurrencySymbol is not configured.");
        }

        if (string.IsNullOrWhiteSpace(
                _settings.Culture))
        {
            throw new InvalidOperationException(
                "RegionalSettings:Culture is not configured.");
        }

        if (_settings.DecimalPlaces < 0 ||
            _settings.DecimalPlaces > 4)
        {
            throw new InvalidOperationException(
                "RegionalSettings:DecimalPlaces must be between 0 and 4.");
        }

        try
        {
            CultureInfo.GetCultureInfo(
                _settings.Culture);
        }
        catch (CultureNotFoundException)
        {
            throw new InvalidOperationException(
                $"Invalid culture '{_settings.Culture}' " +
                "configured in RegionalSettings.");
        }
    }

    public string Format(decimal amount)
    {
        return amount.ToString(
            "C",
            _numberFormat);
    }

    public string FormatNumber(decimal amount)
    {
        return amount.ToString(
            $"F{_settings.DecimalPlaces}",
            CultureInfo.InvariantCulture);
    }
}
