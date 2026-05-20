using Lookout.Domain.Entities;

namespace Lookout.Application.Interfaces;

public interface IIncidentRepository
{
    Task<IEnumerable<Incident>> GetAllAsync();
    Task<Incident?> GetByIdAsync(int id);
    Task AddAsync(Incident incident);
}