using IncidentTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace IncidentTracker.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Incident> Incidents => Set<Incident>();
    }
}
