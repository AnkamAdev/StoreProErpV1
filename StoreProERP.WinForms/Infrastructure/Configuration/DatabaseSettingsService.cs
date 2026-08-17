using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using StoreProERP.Data.Configuration;

namespace StoreProERP.Infrastructure.Configuration;

public class DatabaseSettingsService
{
    private readonly string _settingsFile;

    public DatabaseSettingsService()
    {
        _settingsFile = Path.Combine(
            AppContext.BaseDirectory,
            "appsettings.json");
    }

    public SqlConnectionStringBuilder Load()
    {
        IConfiguration configuration =
            new ConfigurationBuilder()
                .SetBasePath(
                    AppContext.BaseDirectory)
                .AddJsonFile(
                    "appsettings.json",
                    optional: false,
                    reloadOnChange: false)
                .Build();

        var settings =
            new DatabaseSettings();

        configuration.Bind(
            "Database",
            settings);

        var connectionString =
            DatabaseConnectionStringBuilder.Build(
                settings);

        return new SqlConnectionStringBuilder(
            connectionString);
    }

    public void Save(
        SqlConnectionStringBuilder builder)
    {
        if (builder == null)
            throw new ArgumentNullException(
                nameof(builder));

        var json =
            File.ReadAllText(
                _settingsFile);

        var root =
            JObject.Parse(json);

        var database =
            root["Database"] as JObject;

        if (database == null)
        {
            database = new JObject();

            root["Database"] =
                database;
        }

        // Windows Authentication only
        database["ServerName"] =
            builder.DataSource;

        database["DatabaseName"] =
            builder.InitialCatalog;

        database["Authentication"] =
            "Windows";

        database["TrustServerCertificate"] =
            builder.TrustServerCertificate;

        File.WriteAllText(
            _settingsFile,
            root.ToString());
    }
}