using Lookout.Domain.Entities;

namespace Lookout.Application.Interfaces;

public interface IDeviceRepository
{
    Task<IEnumerable<Device>> GetAllAsync();
    Task<Device?> GetByNameAsync(string name);
    Task AddAsync(Device device);
}