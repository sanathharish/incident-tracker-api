using IncidentTracker.Models;
using IncidentTracker.Services.Interfaces;
using IncidentTracker.Data;


namespace IncidentTracker.Services
{
    public class IncidentService : IIncidentService
    {
        private readonly AppDbContext _context;

        public IncidentService(AppDbContext context)
        {
            _context = context;
        }


        public Incident CreateIncident(string title, string description, IncidentSeverity severity)
        {
            var incident = new Incident
            {
                Title = title,
                Description = description,
                Severity = severity,
                Status = IncidentStatus.Open,
                CreatedAt = DateTime.UtcNow
            };

            _context.Incidents.Add(incident);
            _context.SaveChanges();

            return incident;
        }


        public Incident UpdateStatus(int incidentId, IncidentStatus newStatus)
        {
            var incident = _context.Incidents.FirstOrDefault(i => i.Id == incidentId);

            if (incident == null)
                throw new InvalidOperationException("Incident not found");

            ValidateStatusTransition(incident.Status, newStatus);

            incident.Status = newStatus;
            _context.SaveChanges();

            return incident;
        }


        public IEnumerable<Incident> GetAll()
        {
            return _context.Incidents.ToList();
        }


        private void ValidateStatusTransition(IncidentStatus current, IncidentStatus next)
        {
            if (current == IncidentStatus.Open && next == IncidentStatus.Resolved)
                throw new InvalidOperationException(
                    "Incident must be InProgress before it can be resolved");

            if (current == IncidentStatus.Resolved)
                throw new InvalidOperationException(
                    "Resolved incident cannot be modified");
        }
    }
}
