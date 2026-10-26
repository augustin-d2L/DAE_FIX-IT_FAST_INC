using Microsoft.EntityFrameworkCore;
using MainApp.Models;

namespace MainApp.Data.Context
{
    public class ActivityContext : DbContext
    {
        public DbSet<Activity> Activity { get; set; }

        public ActivityContext(DbContextOptions<ActivityContext> options) : base(options)
        {
        }
    }
}
