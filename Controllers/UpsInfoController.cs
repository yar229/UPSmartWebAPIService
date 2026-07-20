using Microsoft.AspNetCore.Mvc;
using UpsInfoService.Services;

namespace UpsInfoService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UpsInfoController : ControllerBase
{
    private readonly UpsInfoCache _cache;

    public UpsInfoController(UpsInfoCache cache)
    {
        _cache = cache;
    }

    [HttpGet("latest")]
    public async Task<IActionResult> GetLatest()
    {
        var record = await _cache.GetLatestAsync();
        if (record is null)
            return NotFound("No data available.");
        var timeago = (DateTime.Now - record.Time).ToString(@"hh\:mm\:ss"); ;
        return Ok(new { record.Time, record.BatteryCapacity, record.BatteryRemainingTime, PassedTime = timeago, record.Load, record.BatteryVolt });
    }

    [HttpGet("health")]
    public IActionResult GetHealth()
    {
        var status = new
        {
            Healthy = _cache.Healthy,
            LastUpdatedUtc = _cache.LastUpdatedUtc,
            ErrorMessage = _cache.ErrorMessage
        };

        return _cache.Healthy ? Ok(status) : StatusCode(503, status);
    }
}
