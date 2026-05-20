using Lookout.Application.Interfaces;
using Lookout.Domain.Entities;
using Lookout.Domain.Enums;

namespace Lookout.Simulation;

public class SimulatedIncidentRepository : IIncidentRepository
{
    private readonly List<Incident> _incidents = new()
    {
        new Incident
        {
            Id = 1, Title = "High packet loss on Router-A", DeviceName = "Router-A", Status = IncidentStatus.Open,
            CreatedAt = DateTime.UtcNow.AddHours(-3)
        },
        new Incident
        {
            Id = 2, Title = "Server-C disk usage critical", DeviceName = "Server-C",
            Status = IncidentStatus.Investigating, CreatedAt = DateTime.UtcNow.AddHours(-1)
        },

    };

    public Task<IEnumerable<Incident>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<Incident>>(_incidents);
    }

    public Task<Incident?> GetByIdAsync(int id)
    {
        return Task.FromResult(_incidents.FirstOrDefault(i => i.Id == id));
    }

    public Task AddAsync(Incident incident)
    {
        incident.Id = _incidents.Count > 0 ? _incidents.Max(i => i.Id) + 1 : 1;
        _incidents.Add(incident);
        return Task.CompletedTask;
    }
}