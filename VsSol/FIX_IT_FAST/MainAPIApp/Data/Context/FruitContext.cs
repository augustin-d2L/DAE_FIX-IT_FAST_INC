using Microsoft.EntityFrameworkCore;

namespace MainAPIApp.Data.Context
{
    public class FruitContext : DbContext
    {
        public DbSet<Fruit> Fruit { get; set; }

        public FruitContext(DbContextOptions<FruitContext> options) : base(options)
        {
        }
    }
}
