namespace UpsInfoService.Services;

public class SqliteDbLocator
{
    private readonly string _searchPath;
    private readonly ILogger<SqliteDbLocator> _logger;

    public SqliteDbLocator(IConfiguration configuration, ILogger<SqliteDbLocator> logger)
    {
        _searchPath = configuration.GetValue<string>("Sqlite:SearchPath") ?? ".";
        _logger = logger;
    }

    public string? FindLatestDatabase()
    {
        if (!Directory.Exists(_searchPath))
        {
            _logger.LogWarning("Search path does not exist: {Path}", _searchPath);
            return null;
        }

        var dbFiles = Directory.GetFiles(_searchPath, "*.db")
            .Concat(Directory.GetFiles(_searchPath, "*.sqlite"))
            .Concat(Directory.GetFiles(_searchPath, "*.sqlite3"))
            .ToArray();

        if (dbFiles.Length == 0)
        {
            _logger.LogWarning("No SQLite databases found in {Path}", _searchPath);
            return null;
        }

        var latest = dbFiles.OrderByDescending(f => new FileInfo(f).LastWriteTimeUtc).First();
        _logger.LogInformation("Found latest database: {Path}", latest);
        return latest;
    }
}
