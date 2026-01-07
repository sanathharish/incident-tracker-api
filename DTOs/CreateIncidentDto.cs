using IncidentTracker.Models;

namespace IncidentTracker.DTOs
{
    public class CreateIncidentDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public IncidentSeverity Severity { get; set; }
    }
}
