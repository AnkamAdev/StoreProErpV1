using Microsoft.Data.SqlClient;
using StoreProERP.Infrastructure.Configuration;

namespace StoreProERP.Infrastructure.Database;

public class DatabaseMaintenanceService
{
    private readonly DatabaseSettingsService _settings;

    public DatabaseMaintenanceService(
        DatabaseSettingsService settings)
    {
        _settings = settings;
    }

    public async Task BackupAsync(string backupFolder)
    {
        if (!Directory.Exists(backupFolder))
        {
            Directory.CreateDirectory(backupFolder);
        }

        var builder = _settings.Load();

        string databaseName = builder.InitialCatalog;

        string fileName =
            $"{databaseName}_{DateTime.Now:yyyyMMdd_HHmmss}.bak";

        string backupFile =
            Path.Combine(backupFolder, fileName);

        string masterConnection =
            new SqlConnectionStringBuilder(builder.ConnectionString)
            {
                InitialCatalog = "master"
            }.ConnectionString;

        await using SqlConnection connection =
            new(masterConnection);

        await connection.OpenAsync();

        string sql =
$"""
BACKUP DATABASE [{databaseName}]
TO DISK = @BackupFile
WITH INIT,
     FORMAT,
     STATS = 10;
""";

        await using SqlCommand command =
            new(sql, connection);

        command.Parameters.AddWithValue(
            "@BackupFile",
            backupFile);

        command.CommandTimeout = 0;

        await command.ExecuteNonQueryAsync();
    }

    public async Task RestoreAsync(string backupFile)
    {
        if (!File.Exists(backupFile))
            throw new FileNotFoundException(
                "Backup file not found.");

        var builder = _settings.Load();

        string databaseName = builder.InitialCatalog;

        string masterConnection =
            new SqlConnectionStringBuilder(builder.ConnectionString)
            {
                InitialCatalog = "master"
            }.ConnectionString;

        await using SqlConnection connection =
            new(masterConnection);

        await connection.OpenAsync();

        string sql =
    $"""
ALTER DATABASE [{databaseName}]
SET SINGLE_USER
WITH ROLLBACK IMMEDIATE;

RESTORE DATABASE [{databaseName}]
FROM DISK = @BackupFile
WITH REPLACE;

ALTER DATABASE [{databaseName}]
SET MULTI_USER;
""";

        await using SqlCommand command =
            new(sql, connection);

        command.Parameters.AddWithValue(
            "@BackupFile",
            backupFile);

        command.CommandTimeout = 0;

        await command.ExecuteNonQueryAsync();
    }
}