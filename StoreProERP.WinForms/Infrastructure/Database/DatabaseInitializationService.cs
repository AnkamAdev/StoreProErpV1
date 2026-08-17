using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StoreProERP.Data.Context;
using StoreProERP.Services.Initialization;
using StoreProERP.Services.Interfaces;

namespace StoreProERP.Infrastructure.Database;

public class DatabaseInitializationService
{
    private readonly IDbContextFactory<ApplicationDbContext>
        _contextFactory;

    private readonly IDatabaseSeeder
        _databaseSeeder;

    public DatabaseInitializationService(
        IDbContextFactory<ApplicationDbContext> contextFactory,
        IDatabaseSeeder databaseSeeder)
    {
        _contextFactory =
            contextFactory;

        _databaseSeeder =
            databaseSeeder;
    }

    public async Task InitializeAsync()
    {
        await EnsureDatabaseExistsAsync();

        await ApplyMigrationsAsync();

        await _databaseSeeder.SeedAsync();
    }

    private async Task EnsureDatabaseExistsAsync()
    {
        await using var context =
            await _contextFactory
                .CreateDbContextAsync();

        var connection =
            context.Database
                .GetDbConnection();

        var builder =
            new SqlConnectionStringBuilder(
                connection.ConnectionString);

        string databaseName =
            builder.InitialCatalog;

        if (string.IsNullOrWhiteSpace(
            databaseName))
        {
            throw new InvalidOperationException(
                "Database name is not configured.");
        }

        string masterConnectionString =
            BuildMasterConnectionString(
                builder);

        await using var masterConnection =
            new SqlConnection(
                masterConnectionString);

        await masterConnection.OpenAsync();

        const string checkDatabaseSql = """
            SELECT DB_ID(@DatabaseName);
            """;

        await using var checkCommand =
            new SqlCommand(
                checkDatabaseSql,
                masterConnection);

        checkCommand.Parameters.AddWithValue(
            "@DatabaseName",
            databaseName);

        var result =
            await checkCommand.ExecuteScalarAsync();

        if (result != null &&
            result != DBNull.Value)
        {
            return;
        }

        string safeDatabaseName =
            databaseName.Replace(
                "]",
                "]]");

        string createDatabaseSql =
            $"CREATE DATABASE [{safeDatabaseName}]";

        await using var createCommand =
            new SqlCommand(
                createDatabaseSql,
                masterConnection);

        await createCommand.ExecuteNonQueryAsync();
    }

    private async Task ApplyMigrationsAsync()
    {
        await using var context =
            await _contextFactory
                .CreateDbContextAsync();

        await context.Database
            .MigrateAsync();
    }

    private static string BuildMasterConnectionString(
        SqlConnectionStringBuilder builder)
    {
        builder.InitialCatalog = "master";

        return builder.ConnectionString;
    }
}