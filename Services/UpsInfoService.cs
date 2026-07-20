using Microsoft.Data.Sqlite;
using UpsInfoService.Models;

namespace UpsInfoService.Services;

public class UpsInfoDataService
{
    private readonly SqliteDbLocator _locator;
    private readonly ILogger<UpsInfoDataService> _logger;

    public UpsInfoDataService(SqliteDbLocator locator, ILogger<UpsInfoDataService> logger)
    {
        _locator = locator;
        _logger = logger;
    }

    public string? FindDatabase() => _locator.FindLatestDatabase();

    public async Task<DataRecord?> ReadLatestRecordAsync(string? dbPath = null)
    {
        dbPath ??= _locator.FindLatestDatabase();
        if (dbPath is null)
        {
            _logger.LogWarning("No database found, cannot read data.");
            return null;
        }

        var connectionString = $"Data Source={dbPath};Mode=ReadOnly;";

        await using var connection = new SqliteConnection(connectionString);
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT Time, BatteryCapacity, BatteryRemainingTime, Load, BatteryVolt FROM data ORDER BY Time DESC LIMIT 1";

        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            _logger.LogWarning("No records found in database {Path}", dbPath);
            return null;
        }

        return new DataRecord
        {
            Time = reader.GetDateTime(0),
            BatteryCapacity = reader.GetDouble(1),
            BatteryRemainingTime = reader.GetDouble(2),
            Load = reader.GetDouble(3),
            BatteryVolt = reader.GetDouble(4)
        };
    }
}
