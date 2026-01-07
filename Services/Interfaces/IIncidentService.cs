using IncidentTracker.Models;

namespace IncidentTracker.Services.Interfaces
{
    public interface IIncidentService
    {
        Incident CreateIncident(string title, string description, IncidentSeverity severity);

        Incident UpdateStatus(int incidentId, IncidentStatus newStatus);

        IEnumerable<Incident> GetAll();
    }
}
