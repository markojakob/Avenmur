using Microsoft.EntityFrameworkCore;

namespace Avenmur.Models
{
    public class AvenmurContext : DbContext
    {
        public AvenmurContext(DbContextOptions<AvenmurContext> options)
            : base(options)
        { 
        }
        public DbSet<Realm> Realms { get; set; }
        public DbSet<Faction> Factions { get; set; }
        public DbSet<Alignment> Alignment { get; set; }
        public DbSet<Species> Species { get; set; }
        public DbSet<Character> Characters { get; set; }
    }
}
