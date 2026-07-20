using UpsInfoService.Models;

namespace UpsInfoService.Services;

public class UpsInfoCache
{
    private readonly UpsInfoDataService _dataService;
    private readonly ILogger<UpsInfoCache> _logger;
    private readonly TimeSpan _ttl;
    private readonly object _lock = new();

    private DataRecord? _latest;
    private string? _databasePath;
    private DateTime _lastUpdatedUtc;
    private bool _healthy;
    private string? _errorMessage;

    public UpsInfoCache(UpsInfoDataService dataService, ILogger<UpsInfoCache> logger, IConfiguration configuration)
    {
        _dataService = dataService;
        _logger = logger;
        var seconds = configuration.GetValue<int?>("Cache:TtlSeconds") ?? 30;
        _ttl = TimeSpan.FromSeconds(seconds);
    }

    public DataRecord? Latest
    {
        get { lock (_lock) return _latest; }
    }

    public string? DatabasePath
    {
        get { lock (_lock) return _databasePath; }
    }

    public DateTime LastUpdatedUtc
    {
        get { lock (_lock) return _lastUpdatedUtc; }
    }

    public bool Healthy
    {
        get { lock (_lock) return _healthy; }
    }

    public string? ErrorMessage
    {
        get { lock (_lock) return _errorMessage; }
    }

    public async Task<DataRecord?> GetLatestAsync()
    {
        lock (_lock)
        {
            if (_latest is not null && DateTime.UtcNow - _lastUpdatedUtc < _ttl)
                return _latest;
        }

        await RefreshAsync();
        return _latest;
    }

    private async Task RefreshAsync()
    {
        try
        {
            var dbPath = _dataService.FindDatabase();
            var record = await _dataService.ReadLatestRecordAsync(dbPath);

            lock (_lock)
            {
                _latest = record;
                _databasePath = dbPath;
                _lastUpdatedUtc = DateTime.UtcNow;
                _healthy = true;
                _errorMessage = null;
            }

            _logger.LogDebug("Cache refreshed: db={DbPath}, hasData={HasData}", dbPath, record is not null);
        }
        catch (Exception ex)
        {
            lock (_lock)
            {
                _healthy = false;
                _errorMessage = ex.Message;
            }

            _logger.LogError(ex, "Cache refresh failed");
        }
    }
}
