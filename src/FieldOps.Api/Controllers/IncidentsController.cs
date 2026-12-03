using FieldOps.Api.Models;
using Microsoft.AspNetCore.Mvc;
using FieldOps.Api.Dtos;
namespace FieldOps.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncidentsController : ControllerBase
{
    private static readonly List<Incident> _incidents =
    [
        new Incident
        {
            Id = 1,
            Title = "Downed power line",
            Description = "Line down across Fowler Ave after the storm.",
            Severity = IncidentSeverity.Critical,
            Latitude = 28.0587,
            Longitude = -82.4139
        },
        new Incident
        {
            Id = 2,
            Title = "Broken traffic signal",
            Description = "Signal stuck on red at intersection.",
            Severity = IncidentSeverity.Medium,
            Latitude = 27.9506,
            Longitude = -82.4572
        },
        new Incident
        {
            Id = 3,
            Title = "Water main leak",
            Description = "Water pooling on sidewalk, pressure dropping.",
            Severity = IncidentSeverity.High,
            Latitude = 28.0395,
            Longitude = -82.5050
        }
    ];

    // GET /api/incidents
    [HttpGet]
    public ActionResult<IEnumerable<Incident>> GetAll()
    {
        var sorted = _incidents.OrderByDescending(i => i.Severity);
        return Ok(sorted);
    }

    // GET /api/incidents/1
    [HttpGet("{id:int}")]
    public ActionResult<Incident> GetById(int id)
    {
        var incident = _incidents.FirstOrDefault(i => i.Id == id);

        if (incident is null)
        {
            return NotFound();
        }

        return Ok(incident);
    }

        // POST /api/incidents
    [HttpPost]
    public ActionResult<Incident> Create(CreateIncidentRequest request)
    {
        var incident = new Incident
        {
            Id = _incidents.Count == 0 ? 1 : _incidents.Max(i => i.Id) + 1,
            Title = request.Title,
            Description = request.Description,
            Severity = request.Severity,
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };

        _incidents.Add(incident);

        return CreatedAtAction(nameof(GetById), new { id = incident.Id }, incident);
    }
}