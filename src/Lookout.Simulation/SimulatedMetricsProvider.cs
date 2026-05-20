using Lookout.Application.Interfaces;
using Lookout.Domain.Entities;

namespace Lookout.Simulation;

public class SimulatedMetricsProvider : IMetricsProvider
{
    
    public Task<Metric> GetMetricsAsync(string deviceName)
    {
        var rng = new Random(deviceName.GetHashCode() + DateTime.UtcNow.Second);

        return Task.FromResult(new Metric
        {
            DeviceName    = deviceName,
            CpuPercent    = Math.Round(rng.NextDouble() * 60 + 10, 1),
            MemoryPercent = Math.Round(rng.NextDouble() * 50 + 20, 1),
            UptimeSeconds = rng.NextInt64(3600, 864000),
            Timestamp     = DateTime.UtcNow
        });

    }
}