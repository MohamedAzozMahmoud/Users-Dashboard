using Microsoft.EntityFrameworkCore;
using Users_Dashboard.Models;

namespace Users_Dashboard.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }
        
        public DbSet<User> Users { get; set; }

    }
}
