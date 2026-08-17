using Microsoft.Data.SqlClient;

namespace StoreProERP.Data.Configuration;

public static class DatabaseConnectionStringBuilder
{
    public static string Build(
        DatabaseSettings settings)
    {
        if (settings == null)
            throw new ArgumentNullException(
                nameof(settings));

        if (string.IsNullOrWhiteSpace(
            settings.ServerName))
        {
            throw new InvalidOperationException(
                "Database server name is not configured.");
        }

        if (string.IsNullOrWhiteSpace(
            settings.DatabaseName))
        {
            throw new InvalidOperationException(
                "Database name is not configured.");
        }

        if (!string.Equals(
            settings.Authentication,
            "Windows",
            StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Only Windows Authentication is supported.");
        }

        var builder =
            new SqlConnectionStringBuilder
            {
                DataSource =
                    settings.ServerName,

                InitialCatalog =
                    settings.DatabaseName,

                IntegratedSecurity =
                    true,

                TrustServerCertificate =
                    settings.TrustServerCertificate
            };

        return builder.ConnectionString;
    }


    // Compatibility overload for existing
    // ConnectionSettingsForm and other services.
    public static string Build(
        SqlConnectionStringBuilder builder)
    {
        if (builder == null)
            throw new ArgumentNullException(
                nameof(builder));

        return builder.ConnectionString;
    }
}