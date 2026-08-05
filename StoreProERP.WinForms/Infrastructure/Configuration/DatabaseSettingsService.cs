using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;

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
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        string connection =
            configuration.GetConnectionString("DefaultConnection")!;

        return new SqlConnectionStringBuilder(connection);
    }

    public void Save(SqlConnectionStringBuilder builder)
    {
        string json =
            File.ReadAllText(_settingsFile);

        JObject root =
            JObject.Parse(json);

        root["ConnectionStrings"]!["DefaultConnection"] =
            builder.ConnectionString;

        File.WriteAllText(
            _settingsFile,
            root.ToString());
    }
}
