using IncidentTracker.Models;
using IncidentTracker.Services.Interfaces;
using IncidentTracker.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace IncidentTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IncidentsController : ControllerBase
    {
        private readonly IIncidentService _incidentService;

        public IncidentsController(IIncidentService incidentService)
        {
            _incidentService = incidentService;
        }

        // GET: api/incidents
        [HttpGet]
        public ActionResult<IEnumerable<Incident>> GetAll()
        {
            var incidents = _incidentService.GetAll();
            return Ok(incidents);
        }

        // POST: api/incidents
        [HttpPost]
        public ActionResult<Incident> Create(CreateIncidentDto dto)
        {
            var incident = _incidentService.CreateIncident(
                dto.Title,
                dto.Description,
                dto.Severity
            );

            return CreatedAtAction(nameof(GetAll), new { id = incident.Id }, incident);
        }

        // PATCH: api/incidents/{id}/status
        [HttpPatch("{id}/status")]
        public ActionResult<Incident> UpdateStatus(int id, UpdateIncidentStatusDto dto)
        {
            try
            {
                var incident = _incidentService.UpdateStatus(id, dto.Status);
                return Ok(incident);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
