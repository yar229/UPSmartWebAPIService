namespace UpsInfoService.Models;

public class DataRecord
{
    public DateTime Time { get; set; }

    public double BatteryCapacity { get; set; }

    public double BatteryRemainingTime { get; set; }

    public double Load { get; set; }

    public double BatteryVolt { get; set; }
}
