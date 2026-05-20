using Lookout.Domain.Enums;

namespace Lookout.Domain.Entities;

public class Incident
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string DeviceName { get; set; } = string.Empty;
    public IncidentStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}