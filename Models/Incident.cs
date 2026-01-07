using System;

namespace IncidentTracker.Models
{
    public class Incident
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public IncidentSeverity Severity { get; set; }

        public IncidentStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
