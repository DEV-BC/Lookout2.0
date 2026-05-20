using Lookout.Application.Interfaces;
using Lookout.Domain.Entities;
using Lookout.Domain.Enums;

namespace Lookout.Simulation;

public class SimulatedDeviceRepository : IDeviceRepository
{
    private readonly List<Device> _devices = new()
    {
        new Device { Id = 1, Name = "Router-A",   IpAddress = "192.168.1.1", Type = DeviceType.Router,   Status = DeviceStatus.Online },
        new Device { Id = 2, Name = "Switch-B",   IpAddress = "192.168.1.2", Type = DeviceType.Switch,   Status = DeviceStatus.Online },
        new Device { Id = 3, Name = "Server-C",   IpAddress = "192.168.1.3", Type = DeviceType.Server,   Status = DeviceStatus.Offline },
        new Device { Id = 4, Name = "Firewall-D", IpAddress = "192.168.1.4", Type = DeviceType.Firewall, Status = DeviceStatus.Degraded },
    };

    public Task<IEnumerable<Device>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<Device>>(_devices);
    }

    public Task<Device?> GetByNameAsync(string name)
    {
        return Task.FromResult<Device?>(_devices.FirstOrDefault(d => d.Name.Equals(name, StringComparison.OrdinalIgnoreCase)));
    }

    public Task AddAsync(Device device)
    {
        device.Id = _devices.Max(d => d.Id) + 1;
        _devices.Add(device);
        return Task.CompletedTask;
    }
}