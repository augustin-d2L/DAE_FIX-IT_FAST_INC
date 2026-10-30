using Microsoft.EntityFrameworkCore;
using MainApp.Models;

namespace MainApp.Data.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<AppDbContext> DbContext { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}
