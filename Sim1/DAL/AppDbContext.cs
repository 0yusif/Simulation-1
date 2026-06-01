using Microsoft.EntityFrameworkCore;
using RealSimulation1.Models;

namespace RealSimulation1.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Worker> Workers { get; set; }

        
    }
}
