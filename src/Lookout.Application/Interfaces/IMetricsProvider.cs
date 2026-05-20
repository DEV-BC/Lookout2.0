using Lookout.Domain.Entities;

namespace Lookout.Application.Interfaces;

public interface IMetricsProvider
{
    Task<Metric> GetMetricsAsync(string deviceName);
}