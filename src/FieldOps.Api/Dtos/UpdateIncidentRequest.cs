using FieldOps.Api.Models;

namespace FieldOps.Api.Dtos;

public class UpdateIncidentRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IncidentSeverity Severity { get; set; }
    public IncidentStatus Status { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}