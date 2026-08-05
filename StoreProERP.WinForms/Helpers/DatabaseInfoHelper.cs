using Microsoft.Extensions.Configuration;

namespace StoreProERP.Helpers;

public static class DatabaseInfoHelper
{
    public static (string Server, string Database)
        GetDatabaseInfo()
    {
        IConfiguration config =
            new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();

        string connection =
            config.GetConnectionString("DefaultConnection") ?? "";

        var builder =
            new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(connection);

        return (
            builder.DataSource,
            builder.InitialCatalog);
    }
}