using Microsoft.EntityFrameworkCore;
using EventWorker.Models;


namespace EventWorker.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<ProductionEvent> ProductionEvents => Set<ProductionEvent>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
 
    }
}