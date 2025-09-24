using Microsoft.EntityFrameworkCore;
using ApiFut.Models;

namespace ApiFut.Context
{
    public class FutebolContext : DbContext
    {
        public FutebolContext(DbContextOptions<FutebolContext> options) : base(options) { }

        public DbSet<Liga> Ligas { get; set; }
        public DbSet<Time> Times { get; set; }
    }
}
