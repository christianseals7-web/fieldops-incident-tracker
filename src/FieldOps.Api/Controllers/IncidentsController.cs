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

        // PUT /api/incidents/1
    [HttpPut("{id:int}")]
    public ActionResult<Incident> Update(int id, UpdateIncidentRequest request)
    {
        var incident = _incidents.FirstOrDefault(i => i.Id == id);

        if (incident is null)
        {
            return NotFound();
        }

        // Record when an incident becomes resolved, and clear it if reopened.
        // This must run BEFORE Status is overwritten, so we can compare old vs new.
        if (request.Status == IncidentStatus.Resolved && incident.Status != IncidentStatus.Resolved)
        {
            incident.ResolvedAt = DateTime.UtcNow;
        }
        else if (request.Status != IncidentStatus.Resolved)
        {
            incident.ResolvedAt = null;
        }

        incident.Title = request.Title;
        incident.Description = request.Description;
        incident.Severity = request.Severity;
        incident.Status = request.Status;
        incident.Latitude = request.Latitude;
        incident.Longitude = request.Longitude;

        return Ok(incident);
    }

    // DELETE /api/incidents/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var incident = _incidents.FirstOrDefault(i => i.Id == id);

        if (incident is null)
        {
            return NotFound();
        }

        _incidents.Remove(incident);

        return NoContent();
    }
}