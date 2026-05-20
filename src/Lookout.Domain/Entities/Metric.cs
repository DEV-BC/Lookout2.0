namespace Lookout.Domain.Entities;

public class Metric
{
    public string DeviceName { get; set; } = string.Empty;
    public double CpuPercent { get; set; }
    public double MemoryPercent { get; set; }
    public long UptimeSeconds { get; set; }
    public DateTime Timestamp { get; set; }
}