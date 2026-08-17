using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using StoreProERP.Data.Configuration;

namespace StoreProERP.Data.Context;

public class DesignTimeDbContextFactory
    : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(
        string[] args)
    {
        // EF is running from the startup project:
        // StoreProERP.WinForms
        //
        // appsettings.json is located there.
        var applicationDirectory =
            Directory.GetCurrentDirectory();

        var appSettingsFile =
            Path.Combine(
                applicationDirectory,
                "appsettings.json");

        if (!File.Exists(
            appSettingsFile))
        {
            throw new FileNotFoundException(
                "appsettings.json was not found.\n\n" +
                $"Expected file:\n{appSettingsFile}");
        }

        var configuration =
            new ConfigurationBuilder()
                .SetBasePath(
                    applicationDirectory)
                .AddJsonFile(
                    "appsettings.json",
                    optional: false,
                    reloadOnChange: false)
                .Build();

        var databaseSettings =
            new DatabaseSettings();

        configuration.Bind(
            "Database",
            databaseSettings);

        var connectionString =
            DatabaseConnectionStringBuilder.Build(
                databaseSettings);

        var optionsBuilder =
            new DbContextOptionsBuilder<
                ApplicationDbContext>();

        optionsBuilder.UseSqlServer(
            connectionString);

        return new ApplicationDbContext(
            optionsBuilder.Options);
    }
}