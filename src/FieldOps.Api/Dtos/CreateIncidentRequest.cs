using FieldOps.Api.Models;

namespace FieldOps.Api.Dtos;

public class CreateIncidentRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IncidentSeverity Severity { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}